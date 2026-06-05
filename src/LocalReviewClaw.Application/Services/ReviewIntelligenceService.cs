using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Domain.Entities;

namespace LocalReviewClaw.Application.Services;

public sealed class ReviewIntelligenceService(
    IProductRepository products,
    IReviewRepository reviews,
    IXTwitterSearchService twitter,
    IOllamaAnalysisService ollama) : IReviewIntelligenceService
{
    public async Task<SearchReviewsResponse> SearchAsync(SearchReviewsRequest request, CancellationToken cancellationToken)
    {
        ValidateProductSearch(request.ProductName, request.Country, request.MaxResults);

        var product = await GetOrCreateProductAsync(request.ProductName, request.Country, cancellationToken);
        var posts = await twitter.SearchRecentPostsAsync(request.ProductName.Trim(), request.Country.Trim(), request.MaxResults);
        var entities = posts.Select(post => new SocialPost
        {
            ProductId = product.Id,
            Source = post.Source,
            ExternalId = post.ExternalId,
            Text = post.Text,
            AuthorId = post.AuthorId,
            Language = post.Language,
            Url = post.Url,
            PublishedAt = post.PublishedAt
        }).ToList();

        await reviews.SavePostsAsync(product.Id, entities, cancellationToken);

        var job = new ReviewSearchJob
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Country = request.Country.Trim(),
            MaxResults = request.MaxResults,
            IsMonitoringEnabled = request.EnableMonitoring,
            Status = "Completed",
            LastRunAt = DateTimeOffset.UtcNow,
            NextRunAt = DateTimeOffset.UtcNow.AddHours(6)
        };

        job = await reviews.AddSearchJobAsync(job, cancellationToken);

        return new SearchReviewsResponse(product.Id, job.Id, product.Name, request.Country.Trim(), posts.Count, posts);
    }

    public async Task<ProductReviewReportDto> AnalyzeAsync(AnalyzeReviewsRequest request, CancellationToken cancellationToken)
    {
        ValidateProductSearch(request.ProductName, request.Country, request.MaxResults);

        var product = await GetOrCreateProductAsync(request.ProductName, request.Country, cancellationToken);
        var postTexts = request.Posts?.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToList();

        if (postTexts is null || postTexts.Count == 0)
        {
            var storedPosts = await reviews.GetLatestPostsAsync(product.Id, request.MaxResults, cancellationToken);
            postTexts = storedPosts.Select(p => p.Text).ToList();
        }

        if (postTexts.Count == 0)
        {
            var search = await SearchAsync(new SearchReviewsRequest(request.ProductName, request.Country, request.MaxResults), cancellationToken);
            postTexts = search.Posts.Select(p => p.Text).ToList();
        }

        var analysis = await ollama.AnalyzePostsAsync(product.Name, postTexts);
        var report = new ProductReviewReport
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Country = request.Country.Trim(),
            PostsAnalyzed = postTexts.Count,
            AnalysisResult = new SentimentAnalysisResult
            {
                OverallSentiment = analysis.OverallSentiment,
                EstimatedRating = analysis.EstimatedRating,
                PositivePoints = analysis.PositivePoints,
                NegativePoints = analysis.NegativePoints,
                TopComplaints = analysis.TopComplaints,
                TopKeywords = analysis.TopKeywords,
                CustomerPainPoints = analysis.CustomerPainPoints,
                Recommendations = analysis.Recommendations
            }
        };

        return ToDto(await reviews.AddReportAsync(report, cancellationToken));
    }

    public async Task<ProductReviewReportDto?> GetLatestReportAsync(string productName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name is required.", nameof(productName));
        }

        var report = await reviews.GetLatestReportAsync(productName.Trim(), cancellationToken);
        return report is null ? null : ToDto(report);
    }

    public async Task<ProductReviewReportDto> SearchAndAnalyzeAsync(SearchReviewsRequest request, CancellationToken cancellationToken)
    {
        await SearchAsync(request, cancellationToken);
        return await AnalyzeAsync(new AnalyzeReviewsRequest(request.ProductName, request.Country, request.MaxResults), cancellationToken);
    }

    private async Task<Product> GetOrCreateProductAsync(string productName, string country, CancellationToken cancellationToken)
    {
        var trimmed = productName.Trim();
        var product = await products.GetByNameAsync(trimmed, cancellationToken);
        if (product is not null)
        {
            return product;
        }

        return await products.AddAsync(new Product { Name = trimmed, Country = country.Trim() }, cancellationToken);
    }

    private static void ValidateProductSearch(string productName, string country, int maxResults)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name is required.", nameof(productName));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country is required.", nameof(country));
        }

        if (maxResults is < 10 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(maxResults), maxResults, "Max results must be between 10 and 100.");
        }
    }

    private static ProductReviewReportDto ToDto(ProductReviewReport report)
    {
        var result = report.AnalysisResult ?? throw new InvalidOperationException("Report has no analysis result.");

        return new ProductReviewReportDto(
            report.ProductName,
            report.Country,
            result.EstimatedRating,
            result.OverallSentiment,
            result.PositivePoints,
            result.NegativePoints,
            result.TopComplaints,
            result.TopKeywords,
            result.CustomerPainPoints,
            result.Recommendations,
            report.PostsAnalyzed,
            report.CreatedAt);
    }
}
