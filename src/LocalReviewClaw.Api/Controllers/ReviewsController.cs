using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LocalReviewClaw.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public sealed class ReviewsController(
    IReviewIntelligenceService reviews,
    IReviewMarkdownExporter markdownExporter) : ControllerBase
{
    [HttpPost("search")]
    [SwaggerOperation(Summary = "Search X/Twitter recent posts for product reviews and complaints.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Search completed.", typeof(SearchReviewsResponse))]
    public async Task<ActionResult<SearchReviewsResponse>> Search(SearchReviewsRequest request, CancellationToken cancellationToken)
    {
        return Ok(await reviews.SearchAsync(request, cancellationToken));
    }

    [HttpPost("analyze")]
    [SwaggerOperation(Summary = "Analyze product review posts with Ollama and Qwen.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Analysis completed.", typeof(ProductReviewReportDto))]
    public async Task<ActionResult<ProductReviewReportDto>> Analyze(AnalyzeReviewsRequest request, CancellationToken cancellationToken)
    {
        return Ok(await reviews.AnalyzeAsync(request, cancellationToken));
    }

    [HttpGet("report")]
    [SwaggerOperation(Summary = "Get the latest product review report by product name.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Latest report returned.", typeof(ProductReviewReportDto))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No report found.")]
    public async Task<ActionResult<ProductReviewReportDto>> Report([FromQuery] string productName, CancellationToken cancellationToken)
    {
        var report = await reviews.GetLatestReportAsync(productName, cancellationToken);
        return report is null ? NotFound() : Ok(report);
    }

    [HttpGet("report/export-md")]
    [SwaggerOperation(Summary = "Export the latest product review report as Markdown.")]
    [SwaggerResponse(StatusCodes.Status200OK, "Markdown report returned.", typeof(FileContentResult))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "No report found.")]
    public async Task<IActionResult> ExportMarkdown([FromQuery] string productName, CancellationToken cancellationToken)
    {
        var report = await reviews.GetLatestReportAsync(productName, cancellationToken);
        if (report is null)
        {
            return NotFound();
        }

        var markdown = markdownExporter.Export(report);
        var fileName = $"{SanitizeFileName(report.ProductName)}-review-report.md";
        return File(System.Text.Encoding.UTF8.GetBytes(markdown), "text/markdown", fileName);
    }

    private static string SanitizeFileName(string value)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(value.Select(ch => invalidChars.Contains(ch) ? '-' : ch).ToArray());
        return sanitized.Replace(' ', '-').ToLowerInvariant();
    }
}
