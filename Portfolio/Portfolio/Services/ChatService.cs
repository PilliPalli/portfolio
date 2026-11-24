using System.Net;
using System.Net.Http.Json;

namespace Portfolio.Services;

public record ChatMessage(string Role, string Content);
public record ChatSource(string Id, string Title, string Url);

public record ChatReply(string Answer, List<ChatSource> Sources);


public class ChatService(HttpClient http, IConfiguration configuration)
{
    public bool Enabled => configuration.GetValue<bool>("Chat:Enabled");

    public async Task<ChatReply> SendAsync(string message, string language,
        IEnumerable<ChatMessage> history, CancellationToken cancellationToken)
    {
        var baseUrl = configuration["Chat:ApiBaseUrl"];
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var endpoint) ||
            (endpoint.Scheme != "https" && !(endpoint.Scheme == "http" && endpoint.IsLoopback)))
            throw new ChatException("configuration");

        using var response = await http.PostAsJsonAsync(new Uri(endpoint, "/api/chat"),
            new { message, language, history = history.TakeLast(6) }, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            string? code = null;
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var error = await response.Content.ReadFromJsonAsync<ChatError>(cancellationToken);
                code = error?.Detail;
            }

            throw new ChatException(code ?? (response.StatusCode == HttpStatusCode.RequestEntityTooLarge
                ? "context_too_large"
                : "unavailable"));
        }

        var reply = await response.Content.ReadFromJsonAsync<ChatReply>(cancellationToken);
        if(reply is null || string.IsNullOrWhiteSpace(reply.Answer) || reply.Sources is null ||
           reply.Sources.Any(source => source is null || string.IsNullOrWhiteSpace(source.Id) ||
                                       string.IsNullOrWhiteSpace(source.Title) || string.IsNullOrWhiteSpace(source.Url)))
        throw new ChatException("unavailable");

        return reply;
    }

    private record ChatError(string Detail);
}



public class ChatException(string code) : Exception(code)
{
    public string Code { get; } = code;
}