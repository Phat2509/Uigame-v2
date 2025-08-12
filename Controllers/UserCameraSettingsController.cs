using Microsoft.AspNetCore.Mvc;
using Uigame.IService;
using Uigame.Models;
using System;
using System.Threading.Tasks;

namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserCameraSettingsController : ControllerBase
    {
        private readonly IUserCameraSettingsService _service;

        public UserCameraSettingsController(IUserCameraSettingsService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetSettings(int userId)
        {
            try
            {
                var settings = await _service.GetSettingsAsync(userId);

                if (settings == null)
                {
                    // ✅ Tạo mới với giá trị mặc định
                    settings = new UserCameraSettings
                    {
                        UserId = userId,
                        Sensitivity = 2f,
                        SmoothSpeed = 10f,
                        MinXAngle = -30f,
                        MaxXAngle = 30f,
                        MinYAngle = -360f,
                        MaxYAngle = 360f,
                        AudioVolume = 1f
                    };

                    await _service.UpdateSettingsAsync(settings); // ✅ Lưu vào DB
                    Console.WriteLine($"⚠ Không có dữ liệu → đã tạo mặc định cho userId = {userId}");
                }

                return Ok(settings);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Lỗi nội bộ server: " + ex.ToString());
                return StatusCode(500, new { message = "Lỗi server", error = ex.Message });
            }
        }


        [HttpPost("Update")]
        public async Task<IActionResult> UpdateSettings([FromBody] UserCameraSettings settings)
        {
            if (settings == null || settings.UserId == 0)
                return BadRequest("Dữ liệu không hợp lệ!");

            try
            {
                var result = await _service.UpdateSettingsAsync(settings);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi trong UpdateSettings: " + ex.Message);
                return StatusCode(500, "Lỗi nội bộ server khi cập nhật cài đặt.");
            }
        }
    }
}
