namespace Uigame.Models;
using System.ComponentModel.DataAnnotations;

public class AvatarUpdateDto
{
    public int UserId { get; set; }

    [Required]
    public string Avatar { get; set; } = string.Empty;
}