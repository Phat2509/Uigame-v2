using System.ComponentModel.DataAnnotations;

namespace Uigame.Models
{
    public class Register
    {
        public int Id { get; set; }

        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public string? ConfirmPassword { get; set; } 
        
        public string? Name { get; set; }    

        public string? Avatar { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        public int Level { get; set; } = 1;
        public int Exp { get; set; } = 0;
        public int Gold { get; set; } = 0;
        public int Score { get; set; } = 0;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    }
}