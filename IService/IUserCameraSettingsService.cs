using Uigame.Models;
using System.Threading.Tasks;
using Uigame.IService;
using System.Threading.Tasks;

namespace Uigame.IService
{
    public interface IUserCameraSettingsService
{
    Task<UserCameraSettings?> GetSettingsAsync(int userId); // thêm dấu ?
    Task<bool> UpdateSettingsAsync(UserCameraSettings settings);
}
}
