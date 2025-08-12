using Microsoft.EntityFrameworkCore;
using Uigame.appDBContext;
using Uigame.IService;
using Uigame.Models;

namespace Uigame.Service
{
    public class UserProgressService : IUserProgressService
    {
        private readonly GameDbContext _context;

        public UserProgressService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateProgressAsync(UpdateProgressRequest request)
        {
            var user = await _context.NguoiDung.FirstOrDefaultAsync(x => x.Id == request.UserId);

            if (user == null) return false;

            user.Exp += request.Exp;
            user.Gold += request.Gold;
            user.Score += request.Score;

            // Cập nhật level nếu cần, ví dụ 100 exp lên 1 cấp
            while (user.Exp >= 100)
            {
                user.Exp -= 100;
                user.Level += 1;
            }

            _context.NguoiDung.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Register?> GetProgressAsync(int userId)
        {
            return await _context.NguoiDung.FirstOrDefaultAsync(x => x.Id == userId);
        }
    }
}
