using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LocalReviewClaw.Infrastructure.Workers;

public sealed class ReviewMonitoringWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<ReviewMonitoringWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));

        while (!stoppingToken.IsCancellationRequested)
        {
            await RunDueJobsAsync(stoppingToken);
            await timer.WaitForNextTickAsync(stoppingToken);
        }
    }

    private async Task RunDueJobsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IReviewRepository>();
        var intelligence = scope.ServiceProvider.GetRequiredService<IReviewIntelligenceService>();
        var jobs = await repository.GetDueMonitoringJobsAsync(DateTimeOffset.UtcNow, cancellationToken);

        foreach (var job in jobs)
        {
            try
            {
                await intelligence.SearchAndAnalyzeAsync(
                    new SearchReviewsRequest(job.ProductName, job.Country, job.MaxResults, EnableMonitoring: false),
                    cancellationToken);

                job.Status = "Completed";
                job.LastRunAt = DateTimeOffset.UtcNow;
                job.NextRunAt = DateTimeOffset.UtcNow.Add(job.Interval);
                job.ErrorMessage = null;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Scheduled review monitoring failed for product {ProductName}", job.ProductName);
                job.Status = "Failed";
                job.ErrorMessage = ex.Message;
                job.LastRunAt = DateTimeOffset.UtcNow;
                job.NextRunAt = DateTimeOffset.UtcNow.AddMinutes(30);
            }

            await repository.UpdateSearchJobAsync(job, cancellationToken);
        }
    }
}
