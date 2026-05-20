using MangaApp.Core.Abstractions;
using MangaApp.Core.Services;
using MangaApp.Infrastructure.Clients;
using MangaApp.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MangaApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMangaAppInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MangaDexOptions>(configuration.GetSection(MangaDexOptions.SectionName));

        services.AddHttpClient<IMangaDexGateway, MangaDexGateway>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<MangaDexOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.DefaultRequestHeaders.Add("User-Agent", "MangaApp/1.0");
            client.Timeout = TimeSpan.FromSeconds(20);
        });

        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<IMangaCatalogService, MangaCatalogService>();
        services.AddScoped<IReaderService, ReaderService>();

        return services;
    }
}
