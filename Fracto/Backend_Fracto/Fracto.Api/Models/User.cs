using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Fracto.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "User"; // User/Admin

        public ICollection<Appointment>? Appointments { get; set; }
        public ICollection<Rating>? Ratings { get; set; }
    }
}
