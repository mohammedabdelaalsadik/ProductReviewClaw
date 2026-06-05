using LocalReviewClaw.Application.DTOs;

namespace LocalReviewClaw.Application.Abstractions;

public interface IXTwitterSearchService
{
    Task<List<SocialPostDto>> SearchRecentPostsAsync(string productName, string country, int maxResults);
}
