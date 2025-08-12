using System.ComponentModel.DataAnnotations;

namespace Uigame.Models.Requests
{
    public class UserProgressUpdateRequest
    {
        public int UserId { get; set; }
        public int Exp { get; set; }
        public int Gold { get; set; }
        public int Score { get; set; }
    }
}