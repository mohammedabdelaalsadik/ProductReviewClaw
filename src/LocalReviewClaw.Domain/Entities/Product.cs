namespace LocalReviewClaw.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string? Country { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<SocialPost> SocialPosts { get; set; } = [];
    public List<ReviewSearchJob> ReviewSearchJobs { get; set; } = [];
    public List<ProductReviewReport> ReviewReports { get; set; } = [];
}
