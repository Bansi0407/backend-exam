using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Support_Ticket_Management_API.DTO;
using Support_Ticket_Management_API.Enums;
using Support_Ticket_Management_API.Models;
using Support_Ticket_Management_API.NewFolder;
using Support_Ticket_Management_API.Services;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TicketsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        [RoleAuthorize(UserRole.USER)]
        public IActionResult CreateTicket(CreateTicketDto dto)
        {
            var ticket = new Ticket
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = TicketStatus.OPEN,
                CreatedByUserId = dto.UserId
            };

            _db.Ticket.Add(ticket);
            _db.SaveChanges();

            return Ok(ticket);
        }

        [HttpGet]
        [RoleAuthorize(UserRole.MANAGER, UserRole.SUPPORT)]
        public IActionResult GetAllTickets()
        {
            return Ok(_db.Ticket.ToList());
        }
    }
}
