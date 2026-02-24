using Microsoft.AspNetCore.Mvc;
using Support_Ticket_Management_API.DTO;
using Support_Ticket_Management_API.Helpers;
using Support_Ticket_Management_API.Models;
using Microsoft.EntityFrameworkCore;
using Support_Ticket_Management_API.Services;

namespace Support_Ticket_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtHelper _jwt;

        public AuthController(AppDbContext db, JwtHelper jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            
                return Unauthorized("Invalid credentials");

                if (!PasswordHelper.Verify(dto.Password, user.Password))
                    return Unauthorized("Invalid credentials");

                var token = _jwt.GenerateToken(user);
                return Ok(new { token });
            
        }
    }
}
