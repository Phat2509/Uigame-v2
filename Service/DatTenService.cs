using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Uigame.Models;
using Uigame.appDBContext;

namespace Uigame.Services
{
    public class DatTenService : IDatTenService
    {
        private readonly GameDbContext _context;

        public DatTenService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DatTenAsync(DatTenDTO dto)
        {
            var user = await _context.NguoiDung.FindAsync(dto.UserId);
            if (user == null)
                return false;

            user.Name = dto.Name;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<Register?> LayNguoiDungTheoIdAsync(int id)
        {
            return await _context.NguoiDung.FindAsync(id);
        }
    }
}