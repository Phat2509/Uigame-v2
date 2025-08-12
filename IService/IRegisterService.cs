using Uigame.Models;
using System.Threading.Tasks;

namespace Uigame.Services
{
    public interface IRegisterService
    {
        Task<Register> RegisterUserAsync(Register register);
        Task<Register?> GetUserByUsernameAsync(string username);
        Task<Register?> AuthenticateAsync(string tenDangNhap, string matKhauHash);
        Task<bool> UpdateUserProgressByIdAsync(int userId, int exp, int gold, int score);

    }
}

