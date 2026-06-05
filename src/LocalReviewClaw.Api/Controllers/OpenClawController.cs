using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LocalReviewClaw.Api.Controllers;

[ApiController]
[Route("api/openclaw")]
public sealed class OpenClawController(IReviewIntelligenceService reviews) : ControllerBase
{
    [HttpPost("search-product-reviews")]
    [SwaggerOperation(Summary = "OpenClaw tool endpoint for product review intelligence.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Search and analysis completed.", typeof(ProductReviewReportDto))]
    public async Task<ActionResult<ProductReviewReportDto>> SearchProductReviews(
        SearchReviewsRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await reviews.SearchAndAnalyzeAsync(request, cancellationToken));
    }
}
