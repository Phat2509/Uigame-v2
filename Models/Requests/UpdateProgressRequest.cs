namespace Uigame.Models
{
    public class UpdateProgressRequest
    {
        public int UserId { get; set; }
        public int Exp { get; set; }
        public int Gold { get; set; }
        public int Score { get; set; }
    }
}