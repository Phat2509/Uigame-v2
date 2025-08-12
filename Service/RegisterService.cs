using Microsoft.EntityFrameworkCore;
using Uigame.Models;
using Uigame.appDBContext;
using System.Net.Mail;

namespace Uigame.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly GameDbContext _context;

        public RegisterService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<Register> RegisterUserAsync(Register register)
        {
            _context.NguoiDung.Add(register);
            await _context.SaveChangesAsync();
            return register;
        }

        public async Task<Register?> GetUserByUsernameAsync(string username)
        {
            return await _context.NguoiDung.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<Register?> AuthenticateAsync(string tenDangNhap, string matKhauHash)
        {
            return await _context.NguoiDung
                .FirstOrDefaultAsync(u => u.Username == tenDangNhap && u.Password == matKhauHash);
        }

        public async Task<bool> UpdateUserProgressByIdAsync(int userId, int exp, int gold, int score)
        {
            var user = await _context.NguoiDung.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                Console.WriteLine("Không tìm thấy user ID: " + userId);
                return false;
            }

            user.Exp += exp;
            user.Gold += gold;
            user.Score += score;

            await _context.SaveChangesAsync();  // RẤT QUAN TRỌNG
            return true;
        }

    }
}