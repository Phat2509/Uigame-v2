using Uigame.IService;
using Uigame.Models;
using Uigame.appDBContext;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Uigame.Service
{
    public class UserCameraSettingsService : IUserCameraSettingsService
    {
        private readonly GameDbContext _context;

        public UserCameraSettingsService(GameDbContext context)
        {
            _context = context;
        }

        // Đồng bộ nullable với interface
        public async Task<UserCameraSettings?> GetSettingsAsync(int userId)
        {
            return await _context.UserCameraSettings
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<bool> UpdateSettingsAsync(UserCameraSettings settings)
        {
            var existing = await _context.UserCameraSettings.FindAsync(settings.UserId);
            if (existing == null)
            {
                _context.UserCameraSettings.Add(settings);
            }
            else
            {
                existing.Sensitivity = settings.Sensitivity;
                existing.SmoothSpeed = settings.SmoothSpeed;
                existing.MinXAngle = settings.MinXAngle;
                existing.MaxXAngle = settings.MaxXAngle;
                existing.MinYAngle = settings.MinYAngle;
                existing.MaxYAngle = settings.MaxYAngle;
                existing.AudioVolume = settings.AudioVolume;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}