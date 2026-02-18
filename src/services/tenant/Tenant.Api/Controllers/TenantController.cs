using Microsoft.AspNetCore.Mvc;

namespace Tenant.Api.Controllers;

[ApiController]
[Route("tenant")]
public class TenantController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("Tenant service is working");
    }
}