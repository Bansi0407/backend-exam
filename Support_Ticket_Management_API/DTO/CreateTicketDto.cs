using System.ComponentModel.DataAnnotations;
using Support_Ticket_Management_API.Enums;

namespace Support_Ticket_Management_API.DTO
{
    public class CreateTicketDto
    {
        [Required, MinLength(5)]
        public string Title { get; set; } = null!;

        [Required, MinLength(10)]
        public string Description { get; set; } = null!;


        public string UserId { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;
    }
}
