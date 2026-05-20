using MangaApp.Core.Models;
using MangaApp.Core.Queries;

namespace MangaApp.Core.Abstractions;

public interface IMangaCatalogService
{
    Task<IReadOnlyList<MangaSummary>> SearchAsync(MangaSearchQuery query, CancellationToken cancellationToken);
    Task<MangaDetail?> GetDetailAsync(string mangaId, string language, CancellationToken cancellationToken);
}
