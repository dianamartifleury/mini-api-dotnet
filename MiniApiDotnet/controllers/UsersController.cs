using Microsoft.AspNetCore.Mvc;
using MiniApiDotnet.Models;
using MiniApiDotnet.Services;
using Microsoft.AspNetCore.Authorization;


namespace MiniApiDotnet.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetUsers()
        {
            return Ok(_userService.GetAll());
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            var created = _userService.Create(user);
            return Created("", created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User user)
        {
            var updated = _userService.Update(id, user);
            if (!updated) return NotFound();

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var deleted = _userService.Delete(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
