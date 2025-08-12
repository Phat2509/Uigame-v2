using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Uigame.Models;
using Uigame.appDBContext;

namespace Uigame.Services
{
    public class LoginService : ILoginService
    {
        private readonly GameDbContext _context;

        public LoginService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<Register?> AuthenticateAsync(string username, string password)
        {
            // Tìm người dùng trong bảng NguoiDung với Username và Password
            var user = await _context.NguoiDung
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            // Trả về null nếu không tìm thấy
            return user;
        }
    }
}