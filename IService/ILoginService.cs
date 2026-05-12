using System.Threading.Tasks;
using Uigame.Models;

namespace Uigame.Services
{
    public interface ILoginService
    {
        Task<Register?> AuthenticateAsync(string username, string password);
        Task<Register?> GetUserByEmailAsync(string email);
    }
}