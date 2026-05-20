using System.Globalization;
using System.Text;
using System.Text.Json;
using MangaApp.Core.Abstractions;
using MangaApp.Core.Models;
using MangaApp.Core.Queries;
using MangaApp.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace MangaApp.Infrastructure.Clients;

public sealed class MangaDexGateway(HttpClient httpClient, IOptions<MangaDexOptions> options) : IMangaDexGateway
{
    private readonly MangaDexOptions _options = options.Value;
    private sealed record LatestChapterUpdate(string MangaId, string ChapterNumber, DateTimeOffset? PublishedAt);

    public Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken) =>
        SendAsync("/manga/tag", ParseGenres, cancellationToken);

    public Task<IReadOnlyList<MangaSummary>> GetHeroMangaAsync(int limit, CancellationToken cancellationToken) =>
        GetMangaListAsync(
            limit,
            cancellationToken,
            ("availableTranslatedLanguage[]", _options.DefaultLanguage),
            ("order[followedCount]", "desc"),
            ("order[rating]", "desc"));

    public async Task<IReadOnlyList<MangaSummary>> GetLatestMangaAsync(int limit, CancellationToken cancellationToken)
    {
        var chapterParameters = new List<KeyValuePair<string, string>>
        {
            new("limit", Math.Max(limit * 3, limit).ToString(CultureInfo.InvariantCulture)),
            new("translatedLanguage[]", _options.DefaultLanguage),
            new("includes[]", "manga"),
            new("order[readableAt]", "desc")
        };

        foreach (var rating in _options.ContentRating)
        {
            chapterParameters.Add(new("contentRating[]", rating));
        }

        var updates = await SendAsync(BuildPath("/chapter", chapterParameters), root => ParseLatestChapterUpdates(root, limit), cancellationToken);
        if (updates.Count == 0)
        {
            return [];
        }

        var mangaParameters = new List<KeyValuePair<string, string>>
        {
            new("limit", updates.Count.ToString(CultureInfo.InvariantCulture)),
            new("includes[]", "cover_art"),
            new("includes[]", "author")
        };

        foreach (var update in updates)
        {
            mangaParameters.Add(new("ids[]", update.MangaId));
        }

        foreach (var rating in _options.ContentRating)
        {
            mangaParameters.Add(new("contentRating[]", rating));
        }

        var manga = await SendAsync(BuildPath("/manga", mangaParameters), ParseMangaList, cancellationToken);
        var mangaById = manga.ToDictionary(item => item.Id, StringComparer.OrdinalIgnoreCase);

        return updates
            .Select(update => mangaById.TryGetValue(update.MangaId, out var summary)
                ? summary with
                {
                    LatestChapter = update.ChapterNumber,
                    LatestUpdatedAt = update.PublishedAt
                }
                : null)
            .Where(summary => summary is not null)
            .Select(summary => summary!)
            .ToArray();
    }

    public Task<IReadOnlyList<MangaSummary>> GetFeaturedMangaAsync(int limit, CancellationToken cancellationToken) =>
        GetMangaListAsync(
            limit,
            cancellationToken,
            ("availableTranslatedLanguage[]", _options.DefaultLanguage),
            ("order[followedCount]", "desc"));

    public Task<IReadOnlyList<MangaSummary>> SearchMangaAsync(MangaSearchQuery query, CancellationToken cancellationToken)
    {
        var parameters = new List<KeyValuePair<string, string>>
        {
            new("limit", query.PageSize.ToString(CultureInfo.InvariantCulture)),
            new("offset", ((Math.Max(query.Page, 1) - 1) * query.PageSize).ToString(CultureInfo.InvariantCulture)),
            new("includes[]", "cover_art"),
            new("includes[]", "author"),
            new("availableTranslatedLanguage[]", query.Language)
        };

        AddContentRatingParameters(parameters, query.ContentRating);
        AddSortParameters(parameters, query.Sort, !string.IsNullOrWhiteSpace(query.Keyword));

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            parameters.Add(new("title", query.Keyword));
        }

        if (!string.IsNullOrWhiteSpace(query.GenreId))
        {
            parameters.Add(new("includedTags[]", query.GenreId));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            parameters.Add(new("status[]", query.Status));
        }

        if (!string.IsNullOrWhiteSpace(query.OriginalLanguage))
        {
            parameters.Add(new("originalLanguage[]", query.OriginalLanguage));
        }

        if (query.Year is not null)
        {
            parameters.Add(new("year", query.Year.Value.ToString(CultureInfo.InvariantCulture)));
        }

        return SendAsync(BuildPath("/manga", parameters), ParseMangaList, cancellationToken);
    }

    private static void AddContentRatingParameters(List<KeyValuePair<string, string>> parameters, string? contentRating)
    {
        if (!string.IsNullOrWhiteSpace(contentRating))
        {
            parameters.Add(new("contentRating[]", contentRating));
            return;
        }

        parameters.Add(new("contentRating[]", "safe"));
        parameters.Add(new("contentRating[]", "suggestive"));
    }

    private static void AddSortParameters(List<KeyValuePair<string, string>> parameters, string? sort, bool hasKeyword)
    {
        switch (sort)
        {
            case "latest_update":
                parameters.Add(new("order[latestUploadedChapter]", "desc"));
                break;
            case "hot":
                parameters.Add(new("order[followedCount]", "desc"));
                parameters.Add(new("order[rating]", "desc"));
                break;
            case "most_viewed":
                parameters.Add(new("order[followedCount]", "desc"));
                break;
            case "best_rating":
                parameters.Add(new("order[rating]", "desc"));
                break;
            case "newest":
                parameters.Add(new("order[createdAt]", "desc"));
                break;
            case "oldest":
                parameters.Add(new("order[createdAt]", "asc"));
                break;
            case "title_az":
                parameters.Add(new("order[title]", "asc"));
                break;
            default:
                parameters.Add(hasKeyword ? new("order[relevance]", "desc") : new("order[followedCount]", "desc"));
                break;
        }
    }

    public async Task<MangaDetail?> GetMangaDetailAsync(string mangaId, string language, CancellationToken cancellationToken)
    {
        var detailPath = BuildPath($"/manga/{mangaId}", [new("includes[]", "cover_art"), new("includes[]", "author"), new("includes[]", "artist")]);
        using var detailDocument = await SendDocumentAsync(detailPath, cancellationToken);
        if (detailDocument is null)
        {
            return null;
        }

        var root = detailDocument.RootElement;
        if (!root.TryGetProperty("data", out var mangaElement))
        {
            return null;
        }

        var relatedTask = GetRelatedMangaAsync(mangaElement, mangaId, cancellationToken);
        var chaptersTask = SendAsync(
            BuildPath(
                $"/manga/{mangaId}/feed",
                [
                    new("translatedLanguage[]", language),
                    new("limit", "100"),
                    new("includes[]", "scanlation_group"),
                    new("order[volume]", "desc"),
                    new("order[chapter]", "desc")
                ]),
            ParseChapters,
            cancellationToken);

        await Task.WhenAll(chaptersTask, relatedTask);

        return ParseMangaDetail(mangaElement, await chaptersTask, await relatedTask);
    }

    public async Task<ReaderChapter?> GetChapterAsync(string chapterId, CancellationToken cancellationToken)
    {
        using var chapterDocument = await SendDocumentAsync(BuildPath($"/chapter/{chapterId}", [new("includes[]", "manga")]), cancellationToken);
        if (chapterDocument is null)
        {
            return null;
        }

        if (!chapterDocument.RootElement.TryGetProperty("data", out var chapterElement))
        {
            return null;
        }

        using var atHomeDocument = await SendDocumentAsync($"/at-home/server/{chapterId}", cancellationToken);
        if (atHomeDocument is null)
        {
            return null;
        }

        return ParseReaderChapter(chapterElement, atHomeDocument.RootElement);
    }

    private Task<IReadOnlyList<MangaSummary>> GetMangaListAsync(
        int limit,
        CancellationToken cancellationToken,
        params (string Key, string Value)[] parameters)
    {
        var queryParameters = new List<KeyValuePair<string, string>>
        {
            new("limit", limit.ToString(CultureInfo.InvariantCulture)),
            new("includes[]", "cover_art"),
            new("includes[]", "author")
        };

        queryParameters.AddRange(parameters.Select(parameter => new KeyValuePair<string, string>(parameter.Key, parameter.Value)));

        foreach (var rating in _options.ContentRating)
        {
            queryParameters.Add(new("contentRating[]", rating));
        }

        return SendAsync(BuildPath("/manga", queryParameters), ParseMangaList, cancellationToken);
    }

    private async Task<T> SendAsync<T>(string path, Func<JsonElement, T> parser, CancellationToken cancellationToken)
    {
        using var document = await SendDocumentAsync(path, cancellationToken);
        return document is null ? parser(default) : parser(document.RootElement);
    }

    private async Task<JsonDocument?> SendDocumentAsync(string path, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync(path, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private IReadOnlyList<Genre> ParseGenres(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Undefined || !root.TryGetProperty("data", out var data))
        {
            return [];
        }

        return data.EnumerateArray()
            .Select(item => new Genre(
                item.GetProperty("id").GetString() ?? string.Empty,
                GetLocalizedValue(item.GetProperty("attributes").GetProperty("name"))))
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .OrderBy(item => item.Name)
            .ToArray();
    }

    private IReadOnlyList<MangaSummary> ParseMangaList(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Undefined || !root.TryGetProperty("data", out var data))
        {
            return [];
        }

        return data.EnumerateArray()
            .Select(ParseMangaSummary)
            .Where(item => !string.IsNullOrWhiteSpace(item.Id))
            .ToArray();
    }

    private IReadOnlyList<LatestChapterUpdate> ParseLatestChapterUpdates(JsonElement root, int limit)
    {
        if (root.ValueKind == JsonValueKind.Undefined || !root.TryGetProperty("data", out var data))
        {
            return [];
        }

        var seenMangaIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updates = new List<LatestChapterUpdate>();

        foreach (var chapter in data.EnumerateArray())
        {
            var attributes = chapter.GetProperty("attributes");
            var pages = attributes.TryGetProperty("pages", out var pagesElement) && pagesElement.ValueKind == JsonValueKind.Number
                ? pagesElement.GetInt32()
                : 0;
            var isUnavailable = attributes.TryGetProperty("isUnavailable", out var unavailableElement) &&
                                unavailableElement.ValueKind == JsonValueKind.True;
            var hasExternalUrl = attributes.TryGetProperty("externalUrl", out var externalUrlElement) &&
                                 externalUrlElement.ValueKind == JsonValueKind.String &&
                                 !string.IsNullOrWhiteSpace(externalUrlElement.GetString());

            if (pages <= 0 || isUnavailable || hasExternalUrl)
            {
                continue;
            }

            var mangaId = GetRelationshipId(chapter, "manga");
            if (string.IsNullOrWhiteSpace(mangaId) || !seenMangaIds.Add(mangaId))
            {
                continue;
            }

            var chapterNumber = attributes.TryGetProperty("chapter", out var chapterElement)
                ? chapterElement.GetString() ?? "..."
                : "...";
            var publishedAt = GetAttributeDate(attributes, "readableAt") ??
                              GetAttributeDate(attributes, "publishAt") ??
                              GetAttributeDate(attributes, "createdAt");

            updates.Add(new LatestChapterUpdate(mangaId, chapterNumber, publishedAt));

            if (updates.Count >= limit)
            {
                break;
            }
        }

        return updates;
    }

    private Task<IReadOnlyList<MangaSummary>> GetRelatedMangaAsync(JsonElement mangaElement, string mangaId, CancellationToken cancellationToken)
    {
        var tagIds = GetTagIds(mangaElement).Take(1).ToArray();
        if (tagIds.Length == 0)
        {
            return Task.FromResult<IReadOnlyList<MangaSummary>>([]);
        }

        var parameters = new List<KeyValuePair<string, string>>
        {
            new("limit", "14"),
            new("includes[]", "cover_art"),
            new("includes[]", "author"),
            new("availableTranslatedLanguage[]", _options.DefaultLanguage),
            new("order[followedCount]", "desc")
        };

        foreach (var tagId in tagIds)
        {
            parameters.Add(new("includedTags[]", tagId));
        }

        foreach (var rating in _options.ContentRating)
        {
            parameters.Add(new("contentRating[]", rating));
        }

        return SendAsync(
            BuildPath("/manga", parameters),
            root => (IReadOnlyList<MangaSummary>)ParseMangaList(root)
                    .Where(item => !string.Equals(item.Id, mangaId, StringComparison.OrdinalIgnoreCase))
                    .Take(12)
                    .ToArray(),
            cancellationToken);
    }

    private MangaSummary ParseMangaSummary(JsonElement element)
    {
        var id = element.GetProperty("id").GetString() ?? string.Empty;
        var attributes = element.GetProperty("attributes");
        var title = GetLocalizedValue(attributes.GetProperty("title"));
        var description = GetOptionalLocalizedValue(attributes, "description");
        var status = attributes.TryGetProperty("status", out var statusElement) ? statusElement.GetString() ?? "unknown" : "unknown";
        var year = attributes.TryGetProperty("year", out var yearElement) && yearElement.ValueKind != JsonValueKind.Null
            ? yearElement.ToString()
            : "N/A";
        var tags = attributes.TryGetProperty("tags", out var tagsElement)
            ? tagsElement.EnumerateArray()
                .Select(tag => GetLocalizedValue(tag.GetProperty("attributes").GetProperty("name")))
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Take(4)
                .ToArray()
            : [];

        var coverFile = GetRelationshipAttribute(element, "cover_art", "fileName");
        var coverUrl = string.IsNullOrWhiteSpace(coverFile)
            ? "/assets/images/avatar.jpg"
            : $"{_options.CoversBaseUrl}/covers/{id}/{coverFile}.512.jpg";

        var latestChapterFromRelationship = GetRelationshipAttribute(element, "chapter", "chapter");
        var latestChapter = !string.IsNullOrWhiteSpace(latestChapterFromRelationship)
            ? latestChapterFromRelationship
            : attributes.TryGetProperty("lastChapter", out var chapterElement)
            ? chapterElement.GetString() ?? "..."
            : "...";
        var latestUpdatedAt = GetRelationshipDate(element, "chapter", "publishAt") ??
                              GetRelationshipDate(element, "chapter", "readableAt") ??
                              GetRelationshipDate(element, "chapter", "updatedAt") ??
                              GetAttributeDate(attributes, "updatedAt");

        return new MangaSummary(
            id,
            title,
            description,
            coverUrl,
            coverUrl,
            status,
            year,
            tags,
            latestChapter,
            latestUpdatedAt,
            ToRatingLabel(attributes.TryGetProperty("contentRating", out var ratingElement) ? ratingElement.GetString() : null));
    }

    private MangaDetail ParseMangaDetail(JsonElement element, IReadOnlyList<ChapterSummary> chapters, IReadOnlyList<MangaSummary> relatedManga)
    {
        var summary = ParseMangaSummary(element);
        var authors = GetRelationshipNames(element, "author");
        var artists = GetRelationshipNames(element, "artist");
        var attributes = element.GetProperty("attributes");
        var originalLanguage = attributes.TryGetProperty("originalLanguage", out var originalLanguageElement)
            ? originalLanguageElement.GetString() ?? string.Empty
            : string.Empty;
        var contentRating = ToRatingLabel(attributes.TryGetProperty("contentRating", out var contentRatingElement)
            ? contentRatingElement.GetString()
            : null);

        return new MangaDetail(
            summary.Id,
            summary.Title,
            summary.Description,
            summary.CoverUrl,
            summary.BannerUrl,
            summary.Status,
            summary.Year,
            authors,
            artists,
            summary.Tags,
            originalLanguage,
            contentRating,
            chapters,
            relatedManga);
    }

    private IReadOnlyList<ChapterSummary> ParseChapters(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Undefined || !root.TryGetProperty("data", out var data))
        {
            return [];
        }

        return data.EnumerateArray()
            .Select(chapter =>
            {
                var attributes = chapter.GetProperty("attributes");
                return new ChapterSummary(
                    chapter.GetProperty("id").GetString() ?? string.Empty,
                    attributes.TryGetProperty("title", out var titleElement) ? titleElement.GetString() ?? "Untitled" : "Untitled",
                    attributes.TryGetProperty("chapter", out var chapterElement) ? chapterElement.GetString() ?? "-" : "-",
                    attributes.TryGetProperty("volume", out var volumeElement) ? volumeElement.GetString() ?? "-" : "-",
                    attributes.TryGetProperty("translatedLanguage", out var languageElement) ? languageElement.GetString() ?? string.Empty : string.Empty,
                    GetRelationshipName(chapter, "scanlation_group"),
                    attributes.TryGetProperty("publishAt", out var publishElement) && publishElement.ValueKind == JsonValueKind.String
                        ? DateTimeOffset.Parse(publishElement.GetString()!, CultureInfo.InvariantCulture)
                        : DateTimeOffset.MinValue);
            })
            .Where(chapter => !string.IsNullOrWhiteSpace(chapter.Id))
            .ToArray();
    }

    private ReaderChapter ParseReaderChapter(JsonElement chapterElement, JsonElement atHomeRoot)
    {
        var attributes = chapterElement.GetProperty("attributes");
        var chapterData = atHomeRoot.GetProperty("chapter");
        var baseUrl = atHomeRoot.GetProperty("baseUrl").GetString() ?? string.Empty;
        var hash = chapterData.GetProperty("hash").GetString() ?? string.Empty;
        var pages = chapterData.GetProperty("data").EnumerateArray()
            .Select(file => $"{baseUrl}/data/{hash}/{file.GetString()}")
            .ToArray();

        var mangaId = string.Empty;
        var mangaTitle = "Manga";

        if (chapterElement.TryGetProperty("relationships", out var relationships))
        {
            foreach (var relationship in relationships.EnumerateArray())
            {
                if (relationship.GetProperty("type").GetString() != "manga")
                {
                    continue;
                }

                mangaId = relationship.GetProperty("id").GetString() ?? string.Empty;

                if (relationship.TryGetProperty("attributes", out var mangaAttributes) &&
                    mangaAttributes.TryGetProperty("title", out var titleElement))
                {
                    mangaTitle = GetLocalizedValue(titleElement);
                }

                break;
            }
        }

        return new ReaderChapter(
            chapterElement.GetProperty("id").GetString() ?? string.Empty,
            mangaId,
            mangaTitle,
            attributes.TryGetProperty("title", out var titleValue) ? titleValue.GetString() ?? "Untitled chapter" : "Untitled chapter",
            attributes.TryGetProperty("chapter", out var chapterNumber) ? chapterNumber.GetString() ?? "-" : "-",
            attributes.TryGetProperty("volume", out var volumeNumber) ? volumeNumber.GetString() ?? "-" : "-",
            pages);
    }

    private static string BuildPath(string path, IEnumerable<KeyValuePair<string, string>> queryParameters)
    {
        var builder = new StringBuilder(path);
        var hasQuery = false;

        foreach (var (key, value) in queryParameters)
        {
            builder.Append(hasQuery ? '&' : '?');
            builder.Append(Uri.EscapeDataString(key));
            builder.Append('=');
            builder.Append(Uri.EscapeDataString(value));
            hasQuery = true;
        }

        return builder.ToString();
    }

    private static string GetLocalizedValue(JsonElement localizations)
    {
        if (localizations.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        if (localizations.TryGetProperty("en", out var english) && english.ValueKind == JsonValueKind.String)
        {
            return english.GetString() ?? string.Empty;
        }

        var first = localizations.EnumerateObject().FirstOrDefault();
        return first.Value.ValueKind == JsonValueKind.String ? first.Value.GetString() ?? string.Empty : string.Empty;
    }

    private static string GetOptionalLocalizedValue(JsonElement parent, string propertyName) =>
        parent.TryGetProperty(propertyName, out var localizedElement)
            ? GetLocalizedValue(localizedElement)
            : string.Empty;

    private static string[] GetRelationshipNames(JsonElement element, string type)
    {
        if (!element.TryGetProperty("relationships", out var relationships))
        {
            return [];
        }

        return relationships.EnumerateArray()
            .Where(relationship => relationship.GetProperty("type").GetString() == type)
            .Select(relationship => relationship.TryGetProperty("attributes", out var attributes) &&
                                    attributes.TryGetProperty("name", out var nameElement)
                ? nameElement.GetString() ?? string.Empty
                : string.Empty)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct()
            .ToArray();
    }

    private static string GetRelationshipName(JsonElement element, string type) =>
        GetRelationshipNames(element, type).FirstOrDefault() ?? string.Empty;

    private static string GetRelationshipId(JsonElement element, string type)
    {
        if (!element.TryGetProperty("relationships", out var relationships))
        {
            return string.Empty;
        }

        foreach (var relationship in relationships.EnumerateArray())
        {
            if (relationship.GetProperty("type").GetString() == type)
            {
                return relationship.GetProperty("id").GetString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static string[] GetTagIds(JsonElement element)
    {
        if (!element.TryGetProperty("attributes", out var attributes) ||
            !attributes.TryGetProperty("tags", out var tags) ||
            tags.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return tags.EnumerateArray()
            .Select(tag => tag.GetProperty("id").GetString() ?? string.Empty)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToArray();
    }

    private static string GetRelationshipAttribute(JsonElement element, string type, string attributeName)
    {
        if (!element.TryGetProperty("relationships", out var relationships))
        {
            return string.Empty;
        }

        foreach (var relationship in relationships.EnumerateArray())
        {
            if (relationship.GetProperty("type").GetString() != type)
            {
                continue;
            }

            if (relationship.TryGetProperty("attributes", out var attributes) &&
                attributes.TryGetProperty(attributeName, out var attributeValue))
            {
                return attributeValue.GetString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    private static DateTimeOffset? GetRelationshipDate(JsonElement element, string type, string attributeName)
    {
        if (!element.TryGetProperty("relationships", out var relationships))
        {
            return null;
        }

        foreach (var relationship in relationships.EnumerateArray())
        {
            if (relationship.GetProperty("type").GetString() != type)
            {
                continue;
            }

            if (relationship.TryGetProperty("attributes", out var attributes))
            {
                return GetAttributeDate(attributes, attributeName);
            }
        }

        return null;
    }

    private static DateTimeOffset? GetAttributeDate(JsonElement attributes, string attributeName)
    {
        if (!attributes.TryGetProperty(attributeName, out var value) || value.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return DateTimeOffset.TryParse(value.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed
            : null;
    }

    private static string ToRatingLabel(string? value) =>
        value switch
        {
            "safe" => "Safe",
            "suggestive" => "Suggestive",
            "erotica" => "Mature",
            _ => "General"
        };
}
