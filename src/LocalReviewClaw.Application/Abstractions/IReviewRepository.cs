using LocalReviewClaw.Domain.Entities;

namespace LocalReviewClaw.Application.Abstractions;

public interface IReviewRepository
{
    Task SavePostsAsync(Guid productId, IReadOnlyCollection<SocialPost> posts, CancellationToken cancellationToken);
    Task<List<SocialPost>> GetLatestPostsAsync(Guid productId, int take, CancellationToken cancellationToken);
    Task<ReviewSearchJob> AddSearchJobAsync(ReviewSearchJob job, CancellationToken cancellationToken);
    Task<List<ReviewSearchJob>> GetDueMonitoringJobsAsync(DateTimeOffset now, CancellationToken cancellationToken);
    Task UpdateSearchJobAsync(ReviewSearchJob job, CancellationToken cancellationToken);
    Task<ProductReviewReport> AddReportAsync(ProductReviewReport report, CancellationToken cancellationToken);
    Task<ProductReviewReport?> GetLatestReportAsync(string productName, CancellationToken cancellationToken);
}
