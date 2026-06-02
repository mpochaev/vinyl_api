using Microsoft.AspNetCore.Mvc;

namespace VinylApi.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            service = "Vinyl API",
            port = 5000
        });
    }
}
