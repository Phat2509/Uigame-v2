using Uigame.Models;
using System.Threading.Tasks;

namespace Uigame.IService
{
    public interface IUserProgressService
    {
        Task<bool> UpdateProgressAsync(UpdateProgressRequest request);
        Task<Register?> GetProgressAsync(int userId);
    }
}
