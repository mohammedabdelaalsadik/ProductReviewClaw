using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Infrastructure.External;
using LocalReviewClaw.Infrastructure.Options;
using LocalReviewClaw.Infrastructure.Persistence;
using LocalReviewClaw.Infrastructure.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LocalReviewClaw.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["POSTGRES_CONNECTION"]
                               ?? configuration.GetConnectionString("Postgres")
                               ?? "Host=localhost;Port=5432;Database=reviewsdb;Username=postgres;Password=postgres";

        services.AddDbContext<ReviewDbContext>(options => options.UseNpgsql(connectionString));

        services.Configure<OllamaOptions>(options =>
        {
            options.BaseUrl = configuration["OLLAMA_BASE_URL"] ?? configuration["Ollama:BaseUrl"] ?? options.BaseUrl;
            options.Model = configuration["OLLAMA_MODEL"] ?? configuration["Ollama:Model"] ?? options.Model;
        });

        services.Configure<XTwitterOptions>(options =>
        {
            options.BearerToken = configuration["X_BEARER_TOKEN"] ?? configuration["XTwitter:BearerToken"] ?? string.Empty;
        });

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        services.AddHttpClient<IXTwitterSearchService, XTwitterSearchService>(client =>
        {
            client.BaseAddress = new Uri("https://api.twitter.com");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient<IOllamaAnalysisService, OllamaAnalysisService>((provider, client) =>
        {
            var options = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<OllamaOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        services.AddHostedService<ReviewMonitoringWorker>();

        return services;
    }
}
