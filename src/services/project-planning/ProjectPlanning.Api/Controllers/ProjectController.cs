using Microsoft.AspNetCore.Mvc;

namespace ProjectPlanning.Api.Controllers;

[ApiController]
[Route("project")]
public class ProjectController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("Project service is working");
    }
}