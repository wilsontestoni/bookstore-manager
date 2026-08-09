using Microsoft.AspNetCore.Mvc;

namespace BookstoreManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class BaseController : ControllerBase
{
    [HttpGet("Healthy")]
    public IActionResult Healthy()
    {
        return Ok("It's working");
    }
}
