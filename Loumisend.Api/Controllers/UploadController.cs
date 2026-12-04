using System.Net;
using Microsoft.AspNetCore.Mvc;
    
namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/upload")]
public class UploadController : ControllerBase
{
    private readonly IConfiguration _config;

    public UploadController(IConfiguration config)
    {
        _config = config;
    }
    [HttpPost]
    public async Task<ActionResult> Upload(IFormFile file)
    {
        if (file.Length == 0)
        {
            return BadRequest("File is empty");
        }

        var storedFileName = Path.GetRandomFileName();
        var filePath = Path.Combine(_config["StoredFilesPath"], storedFileName);

            await using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }
            return Ok(new { storedFileName, fileName = file.FileName, size = file.Length, contentType = file.ContentType });
    }
}