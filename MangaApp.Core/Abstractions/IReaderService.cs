using MangaApp.Core.Models;

namespace MangaApp.Core.Abstractions;

public interface IReaderService
{
    Task<ReaderChapter?> GetChapterAsync(string chapterId, CancellationToken cancellationToken);
}
