using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.Services;
using Uigame.appDBContext;
namespace Uigame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatTenController : ControllerBase
    {
        private readonly IDatTenService _service;

        public DatTenController(IDatTenService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> DatTen([FromBody] DatTenDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Tên không được để trống");

            var result = await _service.DatTenAsync(dto);

            if (!result)
                return NotFound("Không tìm thấy tài khoản");

            return Ok("Đặt tên thành công");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Register>> GetNguoiDung(int id)
        {
            var user = await _service.LayNguoiDungTheoIdAsync(id);
            if (user == null)
                return NotFound("Không tìm thấy người dùng");
            return Ok(user);
        }
    }

}