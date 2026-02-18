using Microsoft.AspNetCore.Mvc;

namespace Resource.Api.Controllers;

[ApiController]
[Route("resource")]
public class ResourceController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("Resource service is working");
    }
}