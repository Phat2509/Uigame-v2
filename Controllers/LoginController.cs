using Microsoft.AspNetCore.Mvc;
using Uigame.Models;
using Uigame.Services;

namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Thông tin đăng nhập không hợp lệ.");
            }

            var user = await _loginService.AuthenticateAsync(loginRequest.Username, loginRequest.Password);
            if (user == null)
            {
                return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email
            });
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
            {
                return BadRequest("Email không được để trống.");
            }

            var user = await _loginService.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                return NotFound("Không tìm thấy người dùng với email này.");
            }

            return Ok(new { Message = "Tài khoản tồn tại. Mật khẩu đã được gửi về email." });
        }
    }
}