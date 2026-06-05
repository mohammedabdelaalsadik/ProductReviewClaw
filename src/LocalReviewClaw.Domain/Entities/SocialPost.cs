namespace LocalReviewClaw.Domain.Entities;

public sealed class SocialPost
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public required string Source { get; set; }
    public required string ExternalId { get; set; }
    public required string Text { get; set; }
    public string? AuthorId { get; set; }
    public string? Language { get; set; }
    public string? Url { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public DateTimeOffset CollectedAt { get; set; } = DateTimeOffset.UtcNow;
}
