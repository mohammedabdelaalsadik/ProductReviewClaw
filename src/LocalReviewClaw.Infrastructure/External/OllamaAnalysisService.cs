using System.Text;
using System.Text.Json;
using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LocalReviewClaw.Infrastructure.External;

public sealed class OllamaAnalysisService(
    HttpClient httpClient,
    IOptions<OllamaOptions> options,
    ILogger<OllamaAnalysisService> logger) : IOllamaAnalysisService
{
    public async Task<SentimentAnalysisResultDto> AnalyzePostsAsync(string productName, List<string> posts)
    {
        if (posts.Count == 0)
        {
            throw new ArgumentException("At least one post is required for analysis.", nameof(posts));
        }

        var prompt = BuildPrompt(productName, posts);
        var request = new
        {
            model = options.Value.Model,
            prompt,
            stream = false,
            format = "json"
        };

        using var response = await httpClient.PostAsync(
            "/api/generate",
            new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json"));

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            logger.LogError("Ollama generate failed with status {StatusCode}: {Error}", response.StatusCode, error);
            throw new InvalidOperationException($"Ollama analysis failed with status {(int)response.StatusCode}.");
        }

        await using var stream = await response.Content.ReadAsStreamAsync();
        var payload = await JsonSerializer.DeserializeAsync<OllamaGenerateResponse>(stream, JsonOptions());
        if (string.IsNullOrWhiteSpace(payload?.Response))
        {
            throw new InvalidOperationException("Ollama returned an empty analysis response.");
        }

        return ParseStrictJson(payload.Response);
    }

    private static SentimentAnalysisResultDto ParseStrictJson(string raw)
    {
        var json = ExtractJsonObject(raw);
        var parsed = JsonSerializer.Deserialize<SentimentAnalysisResultDto>(json, JsonOptions());
        return parsed ?? throw new InvalidOperationException("Ollama response did not match the expected analysis schema.");
    }

    private static string ExtractJsonObject(string raw)
    {
        var start = raw.IndexOf('{');
        var end = raw.LastIndexOf('}');
        if (start < 0 || end <= start)
        {
            throw new InvalidOperationException("Ollama response did not contain a JSON object.");
        }

        return raw[start..(end + 1)];
    }

    private static string BuildPrompt(string productName, List<string> posts)
    {
        var joinedPosts = string.Join("\n", posts.Select((post, index) => $"{index + 1}. {post}"));

        return $$"""
Analyze customer review sentiment for product "{{productName}}" from these social posts.
Consider English and Arabic language content.
Return strict JSON only. Do not include markdown, comments, explanations, or extra fields.

Required JSON schema:
{
  "overallSentiment": "Positive | Negative | Neutral | Mixed",
  "estimatedRating": 0.0,
  "positivePoints": [],
  "negativePoints": [],
  "topComplaints": [],
  "topKeywords": [],
  "customerPainPoints": [],
  "recommendations": []
}

Posts:
{{joinedPosts}}
""";
    }

    private static JsonSerializerOptions JsonOptions() => new(JsonSerializerDefaults.Web);

    private sealed record OllamaGenerateResponse(string? Response);
}
