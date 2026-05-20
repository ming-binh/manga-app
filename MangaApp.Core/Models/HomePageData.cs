namespace MangaApp.Core.Models;

public sealed record HomePageData(
    IReadOnlyList<Genre> Genres,
    IReadOnlyList<MangaSummary> HeroManga,
    IReadOnlyList<MangaSummary> LatestManga,
    IReadOnlyList<MangaSummary> FeaturedManga);
