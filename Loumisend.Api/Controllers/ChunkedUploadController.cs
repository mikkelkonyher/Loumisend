using Loumisend.Api.Data;
using Loumisend.Api.Filters;
using Loumisend.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/uploads")]
[RequireApiKey]
public class ChunkedUploadController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly AppDbcontext _context;

    public ChunkedUploadController(
        IConfiguration config,
        AppDbcontext context)
    {
        _config = config;
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult> StartUpload(StartUploadRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FileName) || request.TotalSize <= 0)
        {
            return BadRequest();
        }
        
        var chunkSizeMb = _config.GetValue<long>("ChunkSizeMb", 50);
        var chunkSize = chunkSizeMb * 1024 * 1024;
        
        var totalChunks = (int)((request.TotalSize + chunkSize - 1) / chunkSize);

        var pendingUpload = new PendingUpload
        {
            Id = Guid.NewGuid(),
            OriginalFileName = request.FileName,
            ContentType = request.ContentType,
            TotalSize = request.TotalSize,
            ChunkSize = chunkSize,
            TotalChunks = totalChunks,
            CreatedAt = DateTime.UtcNow
        };
        
        var chunkPath = Path.Combine(_config["ChunkStoragePath"]!, pendingUpload.Id.ToString());
        Directory.CreateDirectory(chunkPath);
        
        _context.PendingUploads.Add(pendingUpload);
        await _context.SaveChangesAsync();

        var startUploadResponse = new StartUploadResponse
        {
            UploadId =  pendingUpload.Id,
            ChunkSize = chunkSize,
            TotalChunks =  totalChunks

        };
        return Ok(startUploadResponse);
    }
    
}