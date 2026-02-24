using System.ComponentModel.DataAnnotations;

namespace Support_Ticket_Management_API.DTO
{
    public class CommentDto
    {
        [Required, MinLength(1)]
        public string Comment { get; set; } = null!;
    }
}
