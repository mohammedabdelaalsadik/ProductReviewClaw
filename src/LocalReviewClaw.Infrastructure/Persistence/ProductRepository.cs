using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LocalReviewClaw.Infrastructure.Persistence;

public sealed class ProductRepository(ReviewDbContext dbContext) : IProductRepository
{
    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken)
    {
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return product;
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Product?> GetByNameAsync(string productName, CancellationToken cancellationToken)
    {
        return dbContext.Products.FirstOrDefaultAsync(x => x.Name.ToLower() == productName.ToLower(), cancellationToken);
    }

    public Task<List<Product>> ListAsync(CancellationToken cancellationToken)
    {
        return dbContext.Products.OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }
}
