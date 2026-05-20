using MangaApp.Core.Abstractions;
using MangaApp.Core.Queries;
using Microsoft.AspNetCore.Mvc;

namespace MangaApp.API.Controllers;

[ApiController]
[Route("api/manga")]
public sealed class MangaController(IMangaCatalogService mangaCatalogService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] string? genreId,
        [FromQuery] string? sort,
        [FromQuery] string? status,
        [FromQuery] string? contentRating,
        [FromQuery] string? originalLanguage,
        [FromQuery] int? year,
        [FromQuery] string language = "en",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new MangaSearchQuery(keyword, genreId, sort, status, contentRating, originalLanguage, year, language, page, pageSize);
        var response = await mangaCatalogService.SearchAsync(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{mangaId}")]
    public async Task<IActionResult> GetDetail(string mangaId, [FromQuery] string language = "en", CancellationToken cancellationToken = default)
    {
        var response = await mangaCatalogService.GetDetailAsync(mangaId, language, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}
