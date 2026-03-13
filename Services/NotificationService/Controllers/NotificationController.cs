
using Microsoft.AspNetCore.Mvc;

namespace NotificationService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    [HttpPost("send")]
    public IActionResult Send()
    {
        return Ok("Notification sent");
    }
}
