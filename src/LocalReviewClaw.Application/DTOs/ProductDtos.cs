namespace LocalReviewClaw.Application.DTOs;

public sealed record CreateProductRequest(string ProductName, string? Country);

public sealed record ProductDto(Guid Id, string ProductName, string? Country, DateTimeOffset CreatedAt);
