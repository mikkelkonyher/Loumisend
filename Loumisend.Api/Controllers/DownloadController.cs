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
        if (Path.GetFileName(storedFileName) != storedFileName) //Sikrer at input kun er et filnavn uden mapper
        {
            return BadRequest();
        }
        
        var filePath = Path.Combine(_config["StoredFilesPath"], storedFileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }
        
        var fullPath = Path.GetFullPath(filePath);
        return PhysicalFile(fullPath, "application/octet-stream"); // fortæller browseren at det er binær data
    }
}      