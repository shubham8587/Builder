using Microsoft.AspNetCore.Mvc;

namespace Builder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Success = true,
            Message = "Builder API is running successfully."
        });
    }
}