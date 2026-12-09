namespace Loumisend.Api.Models;

public class StoredFile
{
    public string Id { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long Size { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public DateTime ExpiresAt { get; set; }
}