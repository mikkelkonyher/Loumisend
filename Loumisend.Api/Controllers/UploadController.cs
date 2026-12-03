using Microsoft.AspNetCore.Mvc;
    
namespace Loumisend.Api.Controllers;

[ApiController]
[Route("api/upload")]
public class UploadController : ControllerBase
{
    [HttpPost]
    public IActionResult Upload([FromForm] IFormFile file)
    {
        return Ok();
    }
    
}