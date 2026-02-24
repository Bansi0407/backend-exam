using DocumentFormat.OpenXml.Spreadsheet;
using Support_Ticket_Management_API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Support_Ticket_Management_API.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required, MinLength(5)]
        public string Title { get; set; } = string.Empty;

        [Required, MinLength(10)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public TicketStatus Status { get; set; } = TicketStatus.OPEN;

        [Required]
        public TicketPriority Priority { get; set; } = TicketPriority.MEDIUM;

        public string CreatedByUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(CreatedBy))]
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;

        [ForeignKey(nameof(AssignedTo))]
        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


      
    }
}