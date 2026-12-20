using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Portfolio.Services;

namespace Portfolio.Tests.Services;

public class ChatServiceTests
{
    private sealed class Handler(Func<HttpRequestMessage, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => send(request);
    }

    private static IConfiguration Config(string url = "http://localhost:8000") =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Chat:Enabled"] = "true", ["Chat:ApiBaseUrl"] = url
        }).Build();

    [Fact]
    public async Task SendsExpectedContractAndKeepsOnlyThreeHistoryPairs()
    {
        using var http = new HttpClient(new Handler(async request =>
        {
            Assert.Equal("http://localhost:8000/api/chat", request.RequestUri!.ToString());
            var payload = JsonDocument.Parse(await request.Content!.ReadAsStringAsync()).RootElement;
            Assert.Equal("nb", payload.GetProperty("language").GetString());
            Assert.Equal("Skills?", payload.GetProperty("message").GetString());
            Assert.Equal(6, payload.GetProperty("history").GetArrayLength());
            Assert.False(payload.TryGetProperty("model", out _));
            Assert.Null(request.Headers.Authorization);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"answer\":\"C#\",\"sources\":[{\"id\":\"skills\",\"title\":\"Skills\",\"url\":\"#skills\"}]}", Encoding.UTF8, "application/json")
            };
        }));
        var service = new ChatService(http, Config());
        var history = Enumerable.Range(0, 8).Select(i => new ChatMessage(i % 2 == 0 ? "user" : "assistant", "history"));
        var result = await service.SendAsync("Skills?", "nb", history, CancellationToken.None);
        Assert.True(service.Enabled);
        Assert.Equal("C#", result.Answer);
        Assert.Equal("#skills", result.Sources.Single().Url);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"answer\":\"Hello\",\"sources\":null}")]
    [InlineData("{\"answer\":\" \",\"sources\":[]}")]
    [InlineData("{\"answer\":\"Hello\",\"sources\":[null]}")]
    [InlineData("{\"answer\":\"Hello\",\"sources\":[{}]}")]
    public async Task RejectsIncompleteRepliesBeforeRendering(string payload)
    {
        using var http = new HttpClient(new Handler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        })));
        var service = new ChatService(http, Config());
        var error = await Assert.ThrowsAsync<ChatException>(() => service.SendAsync("test", "de", [], CancellationToken.None));
        Assert.Equal("unavailable", error.Code);
    }

    [Theory]
    [InlineData("rate_limit")]
    [InlineData("spend_limit")]
    [InlineData("openai_quota")]
    [InlineData("upstream_rate_limit")]
    public async Task PreservesLimitReason(string reason)
    {
        using var http = new HttpClient(new Handler(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Content = new StringContent($"{{\"detail\":\"{reason}\"}}", Encoding.UTF8, "application/json")
        })));
        var service = new ChatService(http, Config());
        var error = await Assert.ThrowsAsync<ChatException>(() => service.SendAsync("test", "de", [], CancellationToken.None));
        Assert.Equal(reason, error.Code);
    }

    [Theory]
    [InlineData("http://external.example")]
    [InlineData("file:///tmp/test")]
    [InlineData("")]
    public async Task RejectsInvalidOrUnencryptedRemoteEndpoint(string endpoint)
    {
        using var http = new HttpClient(new Handler(_ => throw new Exception("Must not send")));
        var service = new ChatService(http, Config(endpoint));
        var error = await Assert.ThrowsAsync<ChatException>(() => service.SendAsync("test", "de", [], CancellationToken.None));
        Assert.Equal("configuration", error.Code);
    }
}
