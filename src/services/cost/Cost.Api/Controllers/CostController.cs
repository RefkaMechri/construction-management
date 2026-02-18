using Microsoft.AspNetCore.Mvc;

namespace Cost.Api.Controllers;

[ApiController]
[Route("cost")]
public class CostController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("Cost service is working");
    }
}