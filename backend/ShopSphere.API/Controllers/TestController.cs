
using Microsoft.AspNetCore.Mvc;

namespace ShopSphere.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("ShopSphere API is running!");
    }
}
