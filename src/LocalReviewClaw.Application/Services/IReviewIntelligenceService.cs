using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Services;

public interface IReviewIntelligenceService
{
    Task<SearchReviewsResponse> SearchAsync(SearchReviewsRequest request, CancellationToken cancellationToken);
    Task<ProductReviewReportDto> AnalyzeAsync(AnalyzeReviewsRequest request, CancellationToken cancellationToken);
    Task<ProductReviewReportDto?> GetLatestReportAsync(string productName, CancellationToken cancellationToken);
    Task<ProductReviewReportDto> SearchAndAnalyzeAsync(SearchReviewsRequest request, CancellationToken cancellationToken);
}
