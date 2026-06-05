using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Services;

public interface IProductService
{
    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<List<ProductDto>> ListAsync(CancellationToken cancellationToken);
}
