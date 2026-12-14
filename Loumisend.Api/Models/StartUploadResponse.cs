namespace Loumisend.Api.Models;

//DTO
public class StartUploadResponse
{
    public Guid UploadId { get; set; }
    public long ChunkSize { get; set; }
    public int TotalChunks { get; set; }
}