using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Abstractions;

public interface IOllamaAnalysisService
{
    Task<SentimentAnalysisResultDto> AnalyzePostsAsync(string productName, List<string> posts);
}
