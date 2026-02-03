using Microsoft.AspNetCore.Mvc;

namespace MiniApiDotnet.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { status = "OK" });
        }
    }
}
