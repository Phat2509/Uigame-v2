using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Uigame.IService;
using Uigame.appDBContext;

namespace Uigame.Service
{
    public class UserService : IUserService
    {
        private readonly GameDbContext _context;

        public UserService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<bool> UpdateAvatarAsync(int userId, string avatar)
        {
            var user = await _context.NguoiDung.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;

            user.Avatar = avatar;
            await _context.SaveChangesAsync();
            return true;
        }
        
    }
}
