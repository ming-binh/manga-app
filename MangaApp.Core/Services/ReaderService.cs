using MangaApp.Core.Abstractions;
using MangaApp.Core.Models;

namespace MangaApp.Core.Services;

public sealed class ReaderService(IMangaDexGateway gateway) : IReaderService
{
    public Task<ReaderChapter?> GetChapterAsync(string chapterId, CancellationToken cancellationToken) =>
        gateway.GetChapterAsync(chapterId, cancellationToken);
}
