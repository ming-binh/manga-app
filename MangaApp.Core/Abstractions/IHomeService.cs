using MangaApp.Core.Models;

namespace MangaApp.Core.Abstractions;

public interface IHomeService
{
    Task<HomePageData> GetHomePageAsync(CancellationToken cancellationToken);
}
