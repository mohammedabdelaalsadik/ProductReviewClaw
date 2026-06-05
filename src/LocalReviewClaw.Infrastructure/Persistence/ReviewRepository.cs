using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalReviewClaw.Infrastructure.Persistence;

public sealed class ReviewRepository(ReviewDbContext dbContext) : IReviewRepository
{
    public async Task SavePostsAsync(Guid productId, IReadOnlyCollection<SocialPost> posts, CancellationToken cancellationToken)
    {
        foreach (var post in posts)
        {
            var exists = await dbContext.SocialPosts.AnyAsync(
                x => x.Source == post.Source && x.ExternalId == post.ExternalId,
                cancellationToken);

            if (!exists)
            {
                post.ProductId = productId;
                dbContext.SocialPosts.Add(post);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<List<SocialPost>> GetLatestPostsAsync(Guid productId, int take, CancellationToken cancellationToken)
    {
        return dbContext.SocialPosts
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.PublishedAt ?? x.CollectedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReviewSearchJob> AddSearchJobAsync(ReviewSearchJob job, CancellationToken cancellationToken)
    {
        dbContext.ReviewSearchJobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken);
        return job;
    }

    public Task<List<ReviewSearchJob>> GetDueMonitoringJobsAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        return dbContext.ReviewSearchJobs
            .Where(x => x.IsMonitoringEnabled && x.NextRunAt <= now)
            .OrderBy(x => x.NextRunAt)
            .Take(10)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateSearchJobAsync(ReviewSearchJob job, CancellationToken cancellationToken)
    {
        dbContext.ReviewSearchJobs.Update(job);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductReviewReport> AddReportAsync(ProductReviewReport report, CancellationToken cancellationToken)
    {
        dbContext.ProductReviewReports.Add(report);
        await dbContext.SaveChangesAsync(cancellationToken);
        return report;
    }

    public Task<ProductReviewReport?> GetLatestReportAsync(string productName, CancellationToken cancellationToken)
    {
        return dbContext.ProductReviewReports
            .Include(x => x.AnalysisResult)
            .Where(x => x.ProductName.ToLower() == productName.ToLower())
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
