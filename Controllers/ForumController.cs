using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForumController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ForumController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("topics")]
        public async Task<IActionResult> GetThreads()
        {
            var threads = await _context.ForumThreads
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new {
                    t.Id,
                    t.Title,
                    t.Author,
                    Replies = _context.ForumPosts.Count(p => p.ThreadId == t.Id)
                })
                .ToListAsync();
            return Ok(threads);
        }

        [HttpGet("topics/{id}")]
        public async Task<IActionResult> GetThread(int id)
        {
            var thread = await _context.ForumThreads.FindAsync(id);
            if (thread == null) return NotFound();

            var messages = await _context.ForumPosts
                .Where(p => p.ThreadId == id)
                .OrderBy(p => p.CreatedAt)
                .Select(p => new {
                    p.Id,
                    p.Author,
                    p.Content,
                    Date = p.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(new
            {
                thread.Id,
                thread.Title,
                thread.Author,
                Messages = messages
            });
        }

        [HttpPost("topics/{id}/replies")]
        [Authorize]
        public async Task<IActionResult> AddReply(int id, [FromBody] ReplyDto dto)
        {
            var thread = await _context.ForumThreads.FindAsync(id);
            if (thread == null) return NotFound();

            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            var post = new ForumPost
            {
                ThreadId = id,
                Content = dto.Text,
                Author = user?.Name ?? "Гість",
                CreatedAt = DateTime.UtcNow
            };

            _context.ForumPosts.Add(post);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                post.Id,
                post.Author,
                Text = post.Content,
                Date = post.CreatedAt.ToString("dd.MM.yyyy HH:mm")
            });
        }

        [HttpPost("topics")]
        [Authorize]
        public async Task<IActionResult> CreateThread([FromBody] CreateThreadDto dto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            var thread = new ForumThread
            {
                Title = dto.Title,
                Author = user?.Name ?? "Гість",
                CreatedAt = DateTime.UtcNow
            };

            _context.ForumThreads.Add(thread);
            await _context.SaveChangesAsync();

            return Ok(thread);
        }
    }

    public class ReplyDto
    {
        public string Text { get; set; }
    }

    public class CreateThreadDto
    {
        public string Title { get; set; }
    }
}