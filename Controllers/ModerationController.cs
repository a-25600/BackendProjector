using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Модератор,Адміністратор")]
    public class ModerationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ModerationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<object>>> GetPendingUsers()
        {
            var pendingUsers = await _context.Users
                .Where(u => !u.IsApproved)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.RequestedRole
                })
                .ToListAsync();

            return Ok(pendingUsers);
        }

        [HttpGet("articles")]
        public async Task<ActionResult<IEnumerable<object>>> GetPendingArticles()
        {
            var pendingArticles = await _context.Articles
                .Where(a => !a.IsApproved)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Category,
                    a.Author,
                    a.Date
                })
                .ToListAsync();

            return Ok(pendingArticles);
        }

        [HttpPut("users/{id}/approve")]
        public async Task<IActionResult> ApproveUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Користувача не знайдено" });
            }

            user.IsApproved = true;

            user.Role = !string.IsNullOrEmpty(user.RequestedRole) ? user.RequestedRole : "Зареєстрований";

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("articles/{id}/approve")]
        public async Task<IActionResult> ApproveArticle(int id, [FromBody] ApproveArticleDto dto)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound(new { message = "Статтю не знайдено" });

            article.IsApproved = true;
            article.RequiresSubscription = dto.RequiresSubscription;

            await _context.SaveChangesAsync();
            return Ok();
        }

        public class ApproveArticleDto
        {
            public bool RequiresSubscription { get; set; }
        }

        [HttpDelete("articles/{id}")]
        public async Task<IActionResult> RejectArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound(new { message = "Статтю не знайдено" });
            }

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("users/active")]
        public async Task<ActionResult<IEnumerable<object>>> GetActiveUsers()
        {
            var users = await _context.Users
                .Where(u => u.IsApproved && u.Role != "Адміністратор" && u.Role != "Модератор")
                .Select(u => new { u.Id, u.Name, u.Email, u.Role })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPut("users/{id}/block")]
        public async Task<IActionResult> BlockUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Користувача не знайдено" });

            if (user.Role == "Адміністратор" || user.Role == "Модератор")
            {
                return Forbid();
            }

            user.Role = "Заблокований";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Користувача заблоковано" });
        }
    }
}