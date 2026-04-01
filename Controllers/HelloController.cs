using Microsoft.AspNetCore.Mvc;

namespace dotnet_workspace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VijayController : ControllerBase
    {
        // first endpoint
        [HttpGet]
        public IActionResult Hello()
        {
            // IActionResult = can return different responses
            return Ok(new { message = "Hello, Brother! Welcome to ASP.NET Core" });
        }


        // second endpoint
        [HttpGet("{name}")]
        public IActionResult HelloPerson(string name)
        {
            return Ok(new {message = $"Hello {name} what is going on.."});
        }
    }
}