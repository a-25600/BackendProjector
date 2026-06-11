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
    public class PodcastsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PodcastsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPodcasts()
        {
            var podcasts = await _context.Podcasts
                .Where(p => p.IsApproved)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
            return Ok(podcasts);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Адміністратор,Модератор")]
        public async Task<IActionResult> GetPendingPodcasts()
        {
            var podcasts = await _context.Podcasts
                .Where(p => !p.IsApproved)
                .OrderBy(p => p.Date)
                .ToListAsync();
            return Ok(podcasts);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatePodcast([FromBody] CreatePodcastDto dto)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            var authorName = dbUser?.Name ?? "Редакція";

            var userRole = User.FindFirstValue(ClaimTypes.Role);
            bool approveImmediately = (userRole == "Адміністратор");

            var podcast = new Podcast
            {
                Title = dto.Title,
                Description = dto.Description,
                AudioUrl = dto.AudioUrl,
                ImageUrl = dto.ImageUrl ?? "https://via.placeholder.com/800x400",
                Category = dto.Category,
                Author = authorName,
                Date = DateTime.UtcNow,
                IsApproved = approveImmediately
            };

            _context.Podcasts.Add(podcast);
            await _context.SaveChangesAsync();
            return Ok(podcast);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Адміністратор,Модератор")]
        public async Task<IActionResult> ApprovePodcast(int id)
        {
            var podcast = await _context.Podcasts.FindAsync(id);
            if (podcast == null) return NotFound();

            podcast.IsApproved = true;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Адміністратор,Модератор")]
        public async Task<IActionResult> DeletePodcast(int id)
        {
            var podcast = await _context.Podcasts.FindAsync(id);
            if (podcast == null) return NotFound();

            _context.Podcasts.Remove(podcast);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class CreatePodcastDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
    }
}