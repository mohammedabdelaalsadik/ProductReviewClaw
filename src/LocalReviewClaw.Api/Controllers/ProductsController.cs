using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LocalReviewClaw.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductService products) : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(Summary = "Create a product to monitor for review intelligence.")]
    [SwaggerResponse(StatusCodes.Status201Created, "Product created or existing product returned.", typeof(ProductDto))]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { }, product);
    }

    [HttpGet]
    [SwaggerOperation(Summary = "List known products.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Products returned.", typeof(List<ProductDto>))]
    public async Task<ActionResult<List<ProductDto>>> Get(CancellationToken cancellationToken)
    {
        return Ok(await products.ListAsync(cancellationToken));
    }
}
