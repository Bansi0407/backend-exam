using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_API.Models;
using Support_Ticket_Management_API.Services;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
   
        private readonly AppDbContext _context;

        public CommentsController(AppDbContext context) {
            _context = context;
        }

        [HttpGet("ticket/{ticketId}")]
        public async Task<IActionResult> GetCommentsByTicket(int ticketId)
        {

            var comments = await _context.TicketComments
                .Where(c => c.TicketId == ticketId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(comments);
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(TicketComment comment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            comment.CreatedAt = DateTime.Now;

            _context.TicketComments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Comment added successfully",
                commentId = comment.Comment
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, TicketComment comment)
        {
            if (id != comment.CommentId)
                return BadRequest("Comment ID mismatch");

            var existingComment = await _context.TicketComments.FindAsync(id);
            if (existingComment == null)
                return NotFound("Comment not found");

            existingComment.CommentText = comment.CommentText;

            await _context.SaveChangesAsync();
            return Ok("Comment updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.TicketComments.FindAsync(id);
            if (comment == null)
                return NotFound("Comment not found");

            _context.TicketComments.Remove(comment);
            await _context.SaveChangesAsync();

            return Ok("Comment deleted successfully");
        }
    }
}
