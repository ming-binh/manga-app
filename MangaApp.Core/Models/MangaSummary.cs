namespace MangaApp.Core.Models;

public sealed record MangaSummary(
    string Id,
    string Title,
    string Description,
    string CoverUrl,
    string BannerUrl,
    string Status,
    string Year,
    IReadOnlyList<string> Tags,
    string LatestChapter,
    DateTimeOffset? LatestUpdatedAt,
    string RatingLabel);
