namespace MangaApp.Core.Models;

public sealed record MangaDetail(
    string Id,
    string Title,
    string Description,
    string CoverUrl,
    string BannerUrl,
    string Status,
    string Year,
    IReadOnlyList<string> Authors,
    IReadOnlyList<string> Artists,
    IReadOnlyList<string> Tags,
    string OriginalLanguage,
    string ContentRating,
    IReadOnlyList<ChapterSummary> Chapters,
    IReadOnlyList<MangaSummary> RelatedManga);
