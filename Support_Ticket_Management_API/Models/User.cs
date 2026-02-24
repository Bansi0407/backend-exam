using Support_Ticket_Management_API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Support_Ticket_Management_API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(255)]
        public string Email { get; set; } = null!;
        [Required, MaxLength(255)]
        public string Password { get; set; } = null!; // bcrypt hash

        [ForeignKey(nameof(Role))]
        public int RoleId { get; set; }
        public UserRole Role { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
