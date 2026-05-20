using MangaApp.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace MangaApp.API.Controllers;

[ApiController]
[Route("api/chapters")]
public sealed class ChaptersController(IReaderService readerService) : ControllerBase
{
    [HttpGet("{chapterId}")]
    public async Task<IActionResult> Get(string chapterId, CancellationToken cancellationToken)
    {
        var response = await readerService.GetChapterAsync(chapterId, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}
