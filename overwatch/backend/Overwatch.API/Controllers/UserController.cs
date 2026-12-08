using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Overwatch.API.Controllers
{
    /// <summary>Protected user endpoints; requires a valid JWT bearer token.</summary>
    [Authorize]
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        /// <summary>Returns the id and email of the authenticated user, taken from the JWT claims.</summary>
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            return Ok(new { id = userId, email = userEmail, message = "User profile retrieved successfully." });
        }
    }
}