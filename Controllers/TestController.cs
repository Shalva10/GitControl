using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GitControl.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    [HttpGet("TestIt")]
    public IActionResult Get()
    {
        return Ok("Hello World");
    }
}
