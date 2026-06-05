using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Domain.Entities;

namespace LocalReviewClaw.Application.Services;

public sealed class ProductService(IProductRepository products) : IProductService
{
    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ProductName))
        {
            throw new ArgumentException("Product name is required.", nameof(request));
        }

        var existing = await products.GetByNameAsync(request.ProductName.Trim(), cancellationToken);
        if (existing is not null)
        {
            return ToDto(existing);
        }

        var product = new Product
        {
            Name = request.ProductName.Trim(),
            Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim()
        };

        return ToDto(await products.AddAsync(product, cancellationToken));
    }

    public async Task<List<ProductDto>> ListAsync(CancellationToken cancellationToken)
    {
        var list = await products.ListAsync(cancellationToken);
        return list.Select(ToDto).ToList();
    }

    private static ProductDto ToDto(Product product) => new(product.Id, product.Name, product.Country, product.CreatedAt);
}
