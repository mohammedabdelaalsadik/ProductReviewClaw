namespace LocalReviewClaw.Application.DTOs;

public sealed record SearchReviewsRequest(string ProductName, string Country, int MaxResults = 50, bool EnableMonitoring = false);

public sealed record AnalyzeReviewsRequest(string ProductName, string Country, int MaxResults = 50, List<string>? Posts = null);

public sealed record ReviewReportQuery(string ProductName);

public sealed record SocialPostDto(
    string Source,
    string ExternalId,
    string Text,
    string? AuthorId,
    string? Language,
    string? Url,
    DateTimeOffset? PublishedAt);

public sealed record SearchReviewsResponse(
    Guid ProductId,
    Guid SearchJobId,
    string ProductName,
    string Country,
    int Count,
    List<SocialPostDto> Posts);

public sealed record SentimentAnalysisResultDto(
    string OverallSentiment,
    decimal EstimatedRating,
    List<string> PositivePoints,
    List<string> NegativePoints,
    List<string> TopComplaints,
    List<string> TopKeywords,
    List<string> CustomerPainPoints,
    List<string> Recommendations);

public sealed record ProductReviewReportDto(
    string ProductName,
    string Country,
    decimal EstimatedRating,
    string OverallSentiment,
    List<string> PositivePoints,
    List<string> NegativePoints,
    List<string> TopComplaints,
    List<string> TopKeywords,
    List<string> CustomerPainPoints,
    List<string> Recommendations,
    int PostsAnalyzed,
    DateTimeOffset CreatedAt);
