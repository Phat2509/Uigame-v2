using System.Threading.Tasks;
using Uigame.Models;

namespace Uigame.Services
{
    public interface IDatTenService
    {
        Task<bool> DatTenAsync(DatTenDTO dto);

        Task<Register?> LayNguoiDungTheoIdAsync(int id);
    }
}