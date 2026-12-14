namespace Loumisend.Api.Models;

//DTO
public class StartUploadRequest
{
    public string FileName { get; set; } = "";
    public long TotalSize { get; set; }
    public string ContentType { get; set; } = "";
}