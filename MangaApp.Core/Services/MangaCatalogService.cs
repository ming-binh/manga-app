using MangaApp.Core.Abstractions;
using MangaApp.Core.Models;
using MangaApp.Core.Queries;

namespace MangaApp.Core.Services;

public sealed class MangaCatalogService(IMangaDexGateway gateway) : IMangaCatalogService
{
    public Task<IReadOnlyList<MangaSummary>> SearchAsync(MangaSearchQuery query, CancellationToken cancellationToken) =>
        gateway.SearchMangaAsync(query, cancellationToken);

    public Task<MangaDetail?> GetDetailAsync(string mangaId, string language, CancellationToken cancellationToken) =>
        gateway.GetMangaDetailAsync(mangaId, language, cancellationToken);
}
