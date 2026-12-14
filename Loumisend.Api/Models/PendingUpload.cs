namespace Loumisend.Api.Models;

public class PendingUpload
{
    public Guid Id { get; set; }
    public string OriginalFileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long TotalSize { get; set; }
    public long ChunkSize { get; set; }
    public int TotalChunks { get; set; }
    public DateTime CreatedAt { get; set; }
    
}

