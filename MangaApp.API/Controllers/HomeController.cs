using MangaApp.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace MangaApp.API.Controllers;

[ApiController]
[Route("api/home")]
public sealed class HomeController(IHomeService homeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var response = await homeService.GetHomePageAsync(cancellationToken);
        return Ok(response);
    }
}
