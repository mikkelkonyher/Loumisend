using System.Net.Mime;

namespace Loumisend.Api.Models;

//DTO med svar til klienten
public class UploadResponse
{
    public string DownloadUrl { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public long Size { get; set; }
    public string ContentType { get; set; }
    
    public DateTime ExpiresAt { get; set; }
}