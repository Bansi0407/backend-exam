using System.ComponentModel.DataAnnotations;
using Support_Ticket_Management_API.Enums;

namespace Support_Ticket_Management_API.DTO
{
    public class UpdateStatusDto
    {
        [Required]
        public TicketStatus Status { get; set; }
    }
}
