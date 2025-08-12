using Microsoft.AspNetCore.Mvc;
using Uigame.IService;
using Uigame.Models;

namespace Uigame.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProgressController : ControllerBase
    {
        private readonly IUserProgressService _service;

        public UserProgressController(IUserProgressService service)
        {
            _service = service;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateProgress([FromBody] UpdateProgressRequest request)
        {
            var result = await _service.UpdateProgressAsync(request);
            if (!result)
                return NotFound("User not found");

            return Ok("Progress updated successfully");
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProgress(int userId)
        {
            var user = await _service.GetProgressAsync(userId);
            if (user == null)
                return NotFound("User not found");

            return Ok(user);
        }
    }
}
