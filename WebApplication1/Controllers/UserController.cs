using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiWithRoles.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            // This is a placeholder for user-specific data retrieval logic.
            // In a real application, you would typically access a database or other data source.
            return Ok(new { Message = "This is user data." });
        }
    }
}
