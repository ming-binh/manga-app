using MangaApp.Core.Models;
using MangaApp.Core.Queries;

namespace MangaApp.Core.Abstractions;

public interface IMangaDexGateway
{
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<MangaSummary>> GetHeroMangaAsync(int limit, CancellationToken cancellationToken);
    Task<IReadOnlyList<MangaSummary>> GetLatestMangaAsync(int limit, CancellationToken cancellationToken);
    Task<IReadOnlyList<MangaSummary>> GetFeaturedMangaAsync(int limit, CancellationToken cancellationToken);
    Task<IReadOnlyList<MangaSummary>> SearchMangaAsync(MangaSearchQuery query, CancellationToken cancellationToken);
    Task<MangaDetail?> GetMangaDetailAsync(string mangaId, string language, CancellationToken cancellationToken);
    Task<ReaderChapter?> GetChapterAsync(string chapterId, CancellationToken cancellationToken);
}
