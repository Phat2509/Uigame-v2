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
            var user = await _context.NguoiDung
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            return user;
        }

        public async Task<Register?> GetUserByEmailAsync(string email)
        {
            return await _context.NguoiDung
                .FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}