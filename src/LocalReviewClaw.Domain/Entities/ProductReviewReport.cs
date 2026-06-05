namespace LocalReviewClaw.Domain.Entities;

public sealed class ProductReviewReport
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public required string ProductName { get; set; }
    public required string Country { get; set; }
    public int PostsAnalyzed { get; set; }
    public SentimentAnalysisResult? AnalysisResult { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
