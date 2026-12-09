using Loumisend.Api.Data;
using Microsoft.AspNetCore.Mvc;


namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/download")]
public class DownloadController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly AppDbcontext _context;
    public DownloadController(
        IConfiguration config,
        AppDbcontext context)
    {
        _config = config;
        _context = context;
    }

    [HttpGet("{storedFileName}")]
    public async Task<IActionResult> Download(string storedFileName)
    {
        if (Path.GetFileName(storedFileName) != storedFileName) //Sikrer at input kun er et filnavn uden mapper
        {
            return BadRequest();
        }
        
        var storedFile = await _context.StoredFiles.FindAsync(storedFileName);
        if (storedFile == null)
        {
            return NotFound();
        }
        
        if (storedFile.ExpiresAt < DateTime.UtcNow)
        {
            return StatusCode(StatusCodes.Status410Gone);
        }
        
        var filePath = Path.Combine(_config["StoredFilesPath"], storedFileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound();
        }
        
        var fullPath = Path.GetFullPath(filePath);
        return PhysicalFile(fullPath, "application/octet-stream", storedFile.OriginalFileName); // fortæller browseren at det er binær data
    }
}      