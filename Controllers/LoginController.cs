using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.Services;
using Uigame.appDBContext;
using MailKit.Net.Smtp;
using MimeKit;

namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IRegisterService _registerService;
        private readonly GameDbContext _context; // Thêm biến _context

        public LoginController(IRegisterService registerService, GameDbContext context)
        {
            _registerService = registerService;
            _context = context; // Gán _context từ DI
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Thông tin đăng nhập không hợp lệ.");
            }

            var user = await _registerService.AuthenticateAsync(loginRequest.Username, loginRequest.Password);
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

            var user = await _context.NguoiDung.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
            {
                return NotFound("Không tìm thấy người dùng với email này.");
            }

            // Trả về mật khẩu (hoặc gửi email nếu cần bảo mật hơn)
            return Ok(new { Message = "Mật khẩu của bạn là: " + user.Password });
        }
    }
}