using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Адміністратор")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new { u.Id, u.Name, u.Email, u.Role, u.IsApproved })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPut("users/{id}/approve")]
        public async Task<IActionResult> ApproveUser(int id, [FromBody] UpdateRoleDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            user.IsApproved = true;
            user.Role = dto.Role;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Користувача успішно схвалено!" });
        }
    }

    public class UpdateRoleDto
    {
        public string Role { get; set; }
    }
}