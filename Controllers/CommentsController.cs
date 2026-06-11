using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("article/{articleId}")]
        public async Task<ActionResult<IEnumerable<Comment>>> GetComments(int articleId)
        {
            var comments = await _context.Comments
                .Where(c => c.ArticleId == articleId)
                .OrderByDescending(c => c.Date)
                .ToListAsync();

            return Ok(comments);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddComment([FromBody] CreateCommentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Text)) return BadRequest(new { message = "Текст не може бути порожнім." });

            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            var authorName = dbUser?.Name ?? "Невідомий користувач";

            var comment = new Comment
            {
                ArticleId = dto.ArticleId,
                Author = authorName,
                Text = dto.Text,
                Date = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> EditComment(int id, [FromBody] UpdateCommentDto dto)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound(new { message = "Коментар не знайдено" });

            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            bool isModeratorOrAdmin = User.IsInRole("Модератор") || User.IsInRole("Адміністратор");

            if (comment.Author != dbUser?.Name && !isModeratorOrAdmin)
            {
                return Forbid();
            }

            comment.Text = dto.Text;
            await _context.SaveChangesAsync();

            return Ok(comment);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null) return NotFound(new { message = "Коментар не знайдено" });

            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            bool isModeratorOrAdmin = User.IsInRole("Модератор") || User.IsInRole("Адміністратор");

            if (comment.Author != dbUser?.Name && !isModeratorOrAdmin)
            {
                return Forbid();
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Коментар видалено" });
        }
    }

    public class CreateCommentDto
    {
        public int ArticleId { get; set; }
        public string Text { get; set; }
    }

    public class UpdateCommentDto
    {
        public string Text { get; set; }
    }
}