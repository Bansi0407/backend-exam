using System.ComponentModel.DataAnnotations;
using Support_Ticket_Management_API.Enums;

namespace Support_Ticket_Management_API.DTO
{
    public class CreateUserDto
    {
        [Required, MaxLength(255)]
        public string UserName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public UserRole Role { get; set; }
    }
}
