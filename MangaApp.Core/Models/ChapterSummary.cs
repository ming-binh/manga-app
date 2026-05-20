namespace MangaApp.Core.Models;

public sealed record ChapterSummary(
    string Id,
    string Title,
    string ChapterNumber,
    string VolumeNumber,
    string Language,
    string ScanlationGroup,
    DateTimeOffset PublishedAt);
