using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LocalReviewClaw.Infrastructure.Persistence;

public sealed class ReviewDbContextFactory : IDesignTimeDbContextFactory<ReviewDbContext>
{
    public ReviewDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION")
                               ?? "Host=localhost;Port=5432;Database=reviewsdb;Username=postgres;Password=postgres";

        var options = new DbContextOptionsBuilder<ReviewDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ReviewDbContext(options);
    }
}
