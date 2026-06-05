using System.Net.Http.Headers;
using System.Text.Json;
using LocalReviewClaw.Application.Abstractions;
using LocalReviewClaw.Application.DTOs;
using LocalReviewClaw.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LocalReviewClaw.Infrastructure.External;

public sealed class XTwitterSearchService(
    HttpClient httpClient,
    IOptions<XTwitterOptions> options,
    ILogger<XTwitterSearchService> logger) : IXTwitterSearchService
{
    public async Task<List<SocialPostDto>> SearchRecentPostsAsync(string productName, string country, int maxResults)
    {
        var bearerToken = options.Value.BearerToken;
        if (string.IsNullOrWhiteSpace(bearerToken))
        {
            logger.LogWarning("X_BEARER_TOKEN is not configured. Returning no X/Twitter posts.");
            return [];
        }

        var query = $"\"{productName}\" (review OR rating OR complaint OR تجربة OR تقييم OR مشكلة OR رأي)";
        if (!string.IsNullOrWhiteSpace(country))
        {
            query = $"{query} \"{country}\"";
        }

        var url = "/2/tweets/search/recent" +
                  $"?query={Uri.EscapeDataString(query)}" +
                  $"&max_results={Math.Clamp(maxResults, 10, 100)}" +
                  "&tweet.fields=created_at,lang,public_metrics,author_id";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        using var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            logger.LogError("X/Twitter recent search failed with status {StatusCode}: {Error}", response.StatusCode, error);
            throw new InvalidOperationException($"X/Twitter recent search failed with status {(int)response.StatusCode}.");
        }

        await using var stream = await response.Content.ReadAsStreamAsync();
        var payload = await JsonSerializer.DeserializeAsync<TwitterRecentSearchResponse>(stream, JsonOptions());

        return payload?.Data?
            .Where(tweet => !string.IsNullOrWhiteSpace(tweet.Text))
            .Select(tweet => new SocialPostDto(
                "X",
                tweet.Id,
                tweet.Text,
                tweet.AuthorId,
                tweet.Lang,
                $"https://x.com/i/web/status/{tweet.Id}",
                tweet.CreatedAt))
            .ToList() ?? [];
    }

    private static JsonSerializerOptions JsonOptions() => new(JsonSerializerDefaults.Web);

    private sealed record TwitterRecentSearchResponse(List<TweetData>? Data);

    private sealed record TweetData(
        string Id,
        string Text,
        string? AuthorId,
        string? Lang,
        DateTimeOffset? CreatedAt);
}
