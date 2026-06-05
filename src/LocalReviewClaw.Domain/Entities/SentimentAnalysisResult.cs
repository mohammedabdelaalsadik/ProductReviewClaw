namespace LocalReviewClaw.Domain.Entities;

public sealed class SentimentAnalysisResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductReviewReportId { get; set; }
    public ProductReviewReport? ProductReviewReport { get; set; }
    public required string OverallSentiment { get; set; }
    public decimal EstimatedRating { get; set; }
    public List<string> PositivePoints { get; set; } = [];
    public List<string> NegativePoints { get; set; } = [];
    public List<string> TopComplaints { get; set; } = [];
    public List<string> TopKeywords { get; set; } = [];
    public List<string> CustomerPainPoints { get; set; } = [];
    public List<string> Recommendations { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
