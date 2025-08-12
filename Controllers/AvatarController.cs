using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.Services;
using Uigame.appDBContext;
using Uigame.IService;

namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvatarController : ControllerBase
    {
        private readonly IUserService _userService;

        public AvatarController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("CapNhat")]
        public async Task<IActionResult> CapNhatAvatar([FromBody] AvatarUpdateDto dto)
        {
            var result = await _userService.UpdateAvatarAsync(dto.UserId, dto.Avatar);

            if (!result)
                return NotFound("Không tìm thấy người dùng để cập nhật avatar.");

            return Ok(new { message = "Cập nhật avatar thành công!" });
        }
    }
}
