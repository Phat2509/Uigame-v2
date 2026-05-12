using Microsoft.AspNetCore.Mvc;
using Uigame.Models;
using Uigame.Services;
using Uigame.Models.Requests;

namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _registerService;

        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Thông tin đăng ký không hợp lệ.");
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest("Mật khẩu và mật khẩu xác nhận không khớp.");
            }

            var existingUser = await _registerService.GetUserByUsernameAsync(request.Username!);
            if (existingUser != null)
            {
                return Conflict("Tên đăng nhập đã tồn tại.");
            }

            var newUser = new Register
            {
                Username = request.Username,
                Password = request.Password,
                Email = request.Email
            };

            var createdUser = await _registerService.RegisterUserAsync(newUser);

            return CreatedAtAction(
                nameof(GetUserByUsername),
                new { username = createdUser.Username },
                createdUser
            );
        }

        [HttpGet("{username}")]
        public async Task<IActionResult> GetUserByUsername(string username)
        {
            var user = await _registerService.GetUserByUsernameAsync(username);
            if (user == null)
            {
                return NotFound("Người dùng không tồn tại.");
            }

            return Ok(user);
        }

        [HttpPut("update-progress")]
        public async Task<IActionResult> UpdateUserProgress([FromBody] UserProgressUpdateRequest request)
        {
            if (request.UserId <= 0)
            {
                return BadRequest("Thiếu ID người dùng.");
            }

            var success = await _registerService.UpdateUserProgressByIdAsync(request.UserId, request.Exp, request.Gold, request.Score);

            if (!success)
            {
                return NotFound("Không tìm thấy người dùng.");
            }

            return Ok("Cập nhật tiến trình thành công.");
        }

    }
}