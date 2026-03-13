
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    [HttpPost("upload")]
    public IActionResult Upload()
    {
        return Ok("Document uploaded");
    }
}
