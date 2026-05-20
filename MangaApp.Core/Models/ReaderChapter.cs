namespace MangaApp.Core.Models;

public sealed record ReaderChapter(
    string Id,
    string MangaId,
    string MangaTitle,
    string ChapterTitle,
    string ChapterNumber,
    string VolumeNumber,
    IReadOnlyList<string> PageUrls);
