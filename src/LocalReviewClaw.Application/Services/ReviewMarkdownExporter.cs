using System.Text;
using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Services;

public sealed class ReviewMarkdownExporter : IReviewMarkdownExporter
{
    public string Export(ProductReviewReportDto report)
    {
        var builder = new StringBuilder();

        builder.AppendLine($"# Product Review Report: {report.ProductName}");
        builder.AppendLine();
        builder.AppendLine($"Country: {report.Country}");
        builder.AppendLine();
        builder.AppendLine($"Estimated Rating: {report.EstimatedRating:0.0}");
        builder.AppendLine();
        builder.AppendLine($"Overall Sentiment: {report.OverallSentiment}");
        builder.AppendLine();
        AppendList(builder, "Positive Points", report.PositivePoints);
        AppendList(builder, "Negative Points", report.NegativePoints);
        AppendList(builder, "Top Complaints", report.TopComplaints);
        AppendList(builder, "Top Keywords", report.TopKeywords);
        AppendList(builder, "Customer Pain Points", report.CustomerPainPoints);
        AppendList(builder, "Recommendations", report.Recommendations);
        builder.AppendLine("## Metadata");
        builder.AppendLine();
        builder.AppendLine($"- Posts analyzed: {report.PostsAnalyzed}");
        builder.AppendLine($"- Created at: {report.CreatedAt:O}");

        return builder.ToString();
    }

    private static void AppendList(StringBuilder builder, string title, IReadOnlyCollection<string> values)
    {
        builder.AppendLine($"## {title}");
        builder.AppendLine();

        if (values.Count == 0)
        {
            builder.AppendLine("- None");
        }
        else
        {
            foreach (var value in values)
            {
                builder.AppendLine($"- {value}");
            }
        }

        builder.AppendLine();
    }
}
