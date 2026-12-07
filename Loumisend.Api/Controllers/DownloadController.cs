using Microsoft.AspNetCore.Mvc;

namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/download")]
public class DownloadController : ControllerBase
{
    private readonly IConfiguration _config;
    public DownloadController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet("{storedFileName}")]
    public IActionResult Download(string storedFileName)
    {
        return Ok(storedFileName);
    }
}   