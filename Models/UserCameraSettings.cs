using System.ComponentModel.DataAnnotations;

namespace Uigame.Models
{
    public class UserCameraSettings
    {
        [Key]
        public int UserId { get; set; }

        public double Sensitivity { get; set; }
        public double SmoothSpeed { get; set; }

        public double MinXAngle { get; set; }
        public double MaxXAngle { get; set; }
        public double MinYAngle { get; set; }
        public double MaxYAngle { get; set; }

        public double AudioVolume { get; set; }

    }
}
