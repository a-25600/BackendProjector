using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.Role,
                user.HasSubscription,
                user.EmailNotifications,
                user.SmartBandMode,
                user.AvatarUrl
            });
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> ActivateSubscription()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            user.HasSubscription = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Підписку успішно активовано!" });
        }

        [HttpPut("settings")]
        public async Task<IActionResult> UpdateSettings([FromBody] UserSettingsDto dto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            user.EmailNotifications = dto.EmailNotifications;
            user.SmartBandMode = dto.SmartBandMode;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Налаштування успішно збережено" });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.AvatarUrl = dto.AvatarUrl;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Профіль успішно оновлено!" });
        }
    }
    public class UpdateProfileDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? AvatarUrl { get; set; }
    }

    public class UserSettingsDto
    {
        public bool EmailNotifications { get; set; }
        public bool SmartBandMode { get; set; }
    }
}