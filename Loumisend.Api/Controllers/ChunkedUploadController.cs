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
    
    [HttpPut("{uploadId:guid}/chunks/{index:int}")]
    [RequestSizeLimit(60_000_000)]
    [Consumes("application/octet-stream")] 
    public async Task<IActionResult> UploadChunk(Guid uploadId, int index)
    {
        var pendingUpload = await _context.PendingUploads.FindAsync(uploadId);
        if (pendingUpload == null)
        {
            return NotFound();
        }

        if (index < 0 || index >= pendingUpload.TotalChunks)
        {
            return BadRequest();
        }
        
        var chunkFilePath = Path.Combine(_config["ChunkStoragePath"]!,pendingUpload.Id.ToString(),$"chunk-{index}");

        await using (var stream = System.IO.File.Create(chunkFilePath))
        {
            await Request.Body.CopyToAsync(stream);
        }
        
        return NoContent();
    }
    
    [HttpPost("{uploadId:guid}/complete")]
    public async Task<IActionResult> CompleteUpload(Guid uploadId)
    {
        var pendingUpload = await _context.PendingUploads.FindAsync(uploadId);
        if (pendingUpload == null)
        {
            return NotFound();
        }
        
        var chunkDirectory = Path.Combine(_config["ChunkStoragePath"]!, pendingUpload.Id.ToString());

        for (var i = 0; i < pendingUpload.TotalChunks; i++)
        {
            var chunkPath = Path.Combine(chunkDirectory, $"chunk-{i}");

            if (!System.IO.File.Exists(chunkPath))
            {
                return BadRequest($"Missing chunk {i}");
            }
        }
        
        var storedFileName = Path.GetRandomFileName();
        var filePath = Path.Combine(_config["StoredFilesPath"]!, storedFileName);
        var fileExpireDays = _config.GetValue<int>("FileExpiryDays", 7);
        var createdAt = DateTime.UtcNow;

        await using (var finalStream = System.IO.File.Create(filePath))
        {
            for (var i = 0; i < pendingUpload.TotalChunks; i++)
            {
                var chunkPath = Path.Combine(chunkDirectory, $"chunk-{i}");

                await using var chunkStream = System.IO.File.OpenRead(chunkPath);
                await chunkStream.CopyToAsync(finalStream);
            }
        }

        var storedFile = new StoredFile()
        {
            Id = storedFileName,
            OriginalFileName = pendingUpload.OriginalFileName,
            ContentType = pendingUpload.ContentType,
            Size = pendingUpload.TotalSize,
            CreatedAt = createdAt,
            ExpiresAt =  createdAt.AddDays(fileExpireDays)
        };

        var actualSize = new FileInfo(filePath).Length;

        if (actualSize != pendingUpload.TotalSize)
        {
            System.IO.File.Delete(filePath);
            return BadRequest($"Size mismatch: expected {pendingUpload.TotalSize}, got {actualSize}");
        }
            
        _context.StoredFiles.Add(storedFile);
        _context.PendingUploads.Remove(pendingUpload);
        await _context.SaveChangesAsync();

        Directory.Delete(chunkDirectory, recursive: true);
            
        var baseUrl = _config["PublicBaseUrl"]?.TrimEnd('/');
        var downloadUrl = $"{baseUrl}/api/download/{storedFile.Id}";
        
        var uploadResponse = new UploadResponse()
        {
            DownloadUrl = downloadUrl,
            OriginalFileName = storedFile.OriginalFileName,
            Size = storedFile.Size,
            ContentType = storedFile.ContentType,
            ExpiresAt = storedFile.ExpiresAt

        };
        
        return Ok(uploadResponse);
    }
    
}