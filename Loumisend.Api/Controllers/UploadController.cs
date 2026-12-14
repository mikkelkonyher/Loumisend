using System.Net;
using Loumisend.Api.Data;
using Loumisend.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using Loumisend.Api.Filters;

namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/upload")]
public class UploadController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly AppDbcontext _context;

    public UploadController(
        IConfiguration config,
        AppDbcontext context)
    {
        _config = config;
        _context = context;
    }
    [HttpPost]
    [RequireApiKey]
    public async Task<ActionResult> Upload(IFormFile file)
    { 
        if (file.Length == 0)
        {
            return BadRequest("File is empty");
        }

        var storedFileName = Path.GetRandomFileName();
        var filePath = Path.Combine(_config["StoredFilesPath"], storedFileName);
        var fileExpireDays = _config.GetValue<int>("FileExpiryDays", 7);
        var createdAt = DateTime.UtcNow;

            await using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            var storedFile = new StoredFile()
            {
                Id = storedFileName,
                OriginalFileName = file.FileName,
                ContentType = file.ContentType,
                Size = file.Length,
                CreatedAt = createdAt,
                ExpiresAt =  createdAt.AddDays(fileExpireDays)
            };
            
            _context.StoredFiles.Add(storedFile);
            await _context.SaveChangesAsync();
            
            var baseUrl = _config["PublicBaseUrl"]?.TrimEnd('/');
            var downloadUrl = $"{baseUrl}/api/download/{storedFile.Id}";

            var uploadResponse = new UploadResponse()
            {
                DownloadUrl = downloadUrl,
                OriginalFileName = storedFile.OriginalFileName,
                Size = storedFile.Size,
                ContentType = file.ContentType,
                ExpiresAt = storedFile.ExpiresAt

            };
            
            return Ok(uploadResponse);
    }
}