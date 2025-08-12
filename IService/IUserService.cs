using Uigame.Models;
using System.Threading.Tasks;

namespace Uigame.IService
{
    public interface IUserService
    {
        Task<bool> UpdateAvatarAsync(int userId, string avatar);
    }
}
