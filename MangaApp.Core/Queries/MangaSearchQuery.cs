namespace MangaApp.Core.Queries;

public sealed record MangaSearchQuery(
    string? Keyword,
    string? GenreId,
    string? Sort,
    string? Status,
    string? ContentRating,
    string? OriginalLanguage,
    int? Year,
    string Language = "en",
    int Page = 1,
    int PageSize = 20);
