using LocalReviewClaw.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LocalReviewClaw.Infrastructure.Persistence;

public sealed class ReviewDbContext(DbContextOptions<ReviewDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SocialPost> SocialPosts => Set<SocialPost>();
    public DbSet<ReviewSearchJob> ReviewSearchJobs => Set<ReviewSearchJob>();
    public DbSet<SentimentAnalysisResult> SentimentAnalysisResults => Set<SentimentAnalysisResult>();
    public DbSet<ProductReviewReport> ProductReviewReports => Set<ProductReviewReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(250).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(100);
        });

        modelBuilder.Entity<SocialPost>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.Source, x.ExternalId }).IsUnique();
            entity.Property(x => x.Source).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ExternalId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Text).IsRequired();
            entity.Property(x => x.AuthorId).HasMaxLength(100);
            entity.Property(x => x.Language).HasMaxLength(20);
            entity.Property(x => x.Url).HasMaxLength(500);
        });

        modelBuilder.Entity<ReviewSearchJob>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProductName).HasMaxLength(250).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.ErrorMessage).HasMaxLength(1000);
        });

        modelBuilder.Entity<ProductReviewReport>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProductName).HasMaxLength(250).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(100).IsRequired();
            entity.HasOne(x => x.AnalysisResult)
                .WithOne(x => x.ProductReviewReport)
                .HasForeignKey<SentimentAnalysisResult>(x => x.ProductReviewReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SentimentAnalysisResult>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OverallSentiment).HasMaxLength(80).IsRequired();
            entity.Property(x => x.EstimatedRating).HasPrecision(3, 1);
            entity.Property(x => x.PositivePoints).HasConversion(JsonListConverter(), JsonListComparer());
            entity.Property(x => x.NegativePoints).HasConversion(JsonListConverter(), JsonListComparer());
            entity.Property(x => x.TopComplaints).HasConversion(JsonListConverter(), JsonListComparer());
            entity.Property(x => x.TopKeywords).HasConversion(JsonListConverter(), JsonListComparer());
            entity.Property(x => x.CustomerPainPoints).HasConversion(JsonListConverter(), JsonListComparer());
            entity.Property(x => x.Recommendations).HasConversion(JsonListConverter(), JsonListComparer());
        });
    }

    private static ValueConverter<List<string>, string> JsonListConverter()
    {
        return new(
            values => System.Text.Json.JsonSerializer.Serialize(values, (System.Text.Json.JsonSerializerOptions?)null),
            json => System.Text.Json.JsonSerializer.Deserialize<List<string>>(json, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>());
    }

    private static ValueComparer<List<string>> JsonListComparer()
    {
        return new(
            (left, right) => (left ?? new List<string>()).SequenceEqual(right ?? new List<string>()),
            values => values.Aggregate(0, (hash, value) => HashCode.Combine(hash, value.GetHashCode(StringComparison.Ordinal))),
            values => values.ToList());
    }
}
