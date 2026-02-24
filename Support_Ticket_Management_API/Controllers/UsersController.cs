using Microsoft.AspNetCore.Mvc;
using Support_Ticket_Management_API.DTO;
using Support_Ticket_Management_API.Enums;
using Support_Ticket_Management_API.Helpers;
using Support_Ticket_Management_API.Services;
using Support_Ticket_Management_API.Models;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [NewFolder.RoleAuthorize(UserRole.MANAGER)]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsersController(AppDbContext db) => _db = db;

        [HttpPost]
        public IActionResult CreateUser([FromBody] CreateUserDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = dto.UserName,
                Email = dto.Email,
                Password = PasswordHelper.Hash(dto.Password),
                Role = dto.Role
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
        }

        [HttpGet]
        public IActionResult GetUsers() => Ok (_db.Users.ToList());
    }
}
