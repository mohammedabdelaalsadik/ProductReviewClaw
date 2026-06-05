using LocalReviewClaw.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LocalReviewClaw.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IReviewIntelligenceService, ReviewIntelligenceService>();
        services.AddSingleton<IReviewMarkdownExporter, ReviewMarkdownExporter>();
        return services;
    }
}
