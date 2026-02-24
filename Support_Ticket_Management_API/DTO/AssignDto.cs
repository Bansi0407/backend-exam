using System.ComponentModel.DataAnnotations;

namespace Support_Ticket_Management_API.DTO
{
    public class AssignDto
    {
        [Required]
        public int UserId { get; set; }
    }
}
