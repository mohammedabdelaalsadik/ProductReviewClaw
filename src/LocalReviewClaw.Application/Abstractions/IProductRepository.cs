using LocalReviewClaw.Domain.Entities;

namespace LocalReviewClaw.Application.Abstractions;

public interface IProductRepository
{
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Product?> GetByNameAsync(string productName, CancellationToken cancellationToken);
    Task<List<Product>> ListAsync(CancellationToken cancellationToken);
}
