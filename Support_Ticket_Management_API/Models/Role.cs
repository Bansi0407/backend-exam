using System.ComponentModel.DataAnnotations;

using Support_Ticket_Management_API.Enums;

namespace Support_Ticket_Management_API.Models
{
    public class Roles
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public UserRole Name { get; set; }


    }
}
