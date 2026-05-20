using MangaApp.Core.Abstractions;
using MangaApp.Core.Models;

namespace MangaApp.Core.Services;

public sealed class HomeService(IMangaDexGateway gateway) : IHomeService
{
    public async Task<HomePageData> GetHomePageAsync(CancellationToken cancellationToken)
    {
        var genresTask = gateway.GetGenresAsync(cancellationToken);
        var heroTask = gateway.GetHeroMangaAsync(5, cancellationToken);
        var latestTask = gateway.GetLatestMangaAsync(24, cancellationToken);
        var featuredTask = gateway.GetFeaturedMangaAsync(10, cancellationToken);

        await Task.WhenAll(genresTask, heroTask, latestTask, featuredTask);

        return new HomePageData(
            await genresTask,
            await heroTask,
            await latestTask,
            await featuredTask);
    }
}
