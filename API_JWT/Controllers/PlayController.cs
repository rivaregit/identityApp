using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_JWT.Controllers
{
    [Authorize]

    public class PlayController : ControllerBase
    {

        [HttpGet("get-players")]
        public IActionResult GetPlayers()
        {
            return Ok(new { message = "only authorized users can view player" });
        }
    }
}
