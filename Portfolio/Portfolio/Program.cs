using Portfolio.Services;
using Portfolio.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Portfolio;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        // Frontend HTTP Client
        builder.Services.AddScoped(sp => new HttpClient
        {
            BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
        });

        builder.Services.AddSingleton<CommandService>();
        builder.Services.AddScoped<LanguageService>();
        builder.Services.AddSingleton<NavigationService>();
        builder.Services.AddScoped<ChatService>();

        builder.Services.Configure<PortfolioConfig>(
            builder.Configuration.GetSection("Portfolio"));

        await builder.Build().RunAsync();
    }
}
