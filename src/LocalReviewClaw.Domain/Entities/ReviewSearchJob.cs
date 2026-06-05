namespace LocalReviewClaw.Domain.Entities;

public sealed class ReviewSearchJob
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public required string ProductName { get; set; }
    public required string Country { get; set; }
    public int MaxResults { get; set; }
    public bool IsMonitoringEnabled { get; set; }
    public TimeSpan Interval { get; set; } = TimeSpan.FromHours(6);
    public DateTimeOffset? LastRunAt { get; set; }
    public DateTimeOffset NextRunAt { get; set; } = DateTimeOffset.UtcNow.AddHours(6);
    public string Status { get; set; } = "Created";
    public string? ErrorMessage { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
