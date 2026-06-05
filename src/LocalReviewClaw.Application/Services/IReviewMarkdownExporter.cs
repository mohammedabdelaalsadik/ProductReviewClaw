using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Services;

public interface IReviewMarkdownExporter
{
    string Export(ProductReviewReportDto report);
}
