using DotnetDataAnnotations.WebApi.Models.Requests.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotnetDataAnnotations.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpPost("create")]
        public IActionResult Create([FromBody] UserCreateRequest model)
        {
            return Ok("hello world!");
        }
    }
}
