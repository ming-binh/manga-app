namespace MangaApp.Infrastructure.Configuration;

public sealed class MangaDexOptions
{
    public const string SectionName = "MangaDex";

    public string BaseUrl { get; init; } = "https://api.mangadex.org";
    public string CoversBaseUrl { get; init; } = "https://uploads.mangadex.org";
    public string DefaultLanguage { get; init; } = "en";
    public string[] ContentRating { get; init; } = ["safe", "suggestive"];
}
