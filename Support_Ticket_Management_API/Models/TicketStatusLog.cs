using Support_Ticket_Management_API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Support_Ticket_Management_API.Models
{
    public class TicketStatusLog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Ticket))]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;
        [Required]
        public TicketStatus OldStatus { get; set; }
        [Required]
        public TicketStatus NewStatus { get; set; }

        [ForeignKey(nameof(ChangedBy))]
        public int ChangedById { get; set; }
        public User ChangedBy { get; set; } = null!;

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
