using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Security.Claims;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VideosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Video>>> GetVideos()
        {
            return await _context.Videos
                .Where(v => v.IsApproved)
                .OrderByDescending(v => v.DateAdded)
                .ToListAsync();
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Модератор,Адміністратор")]
        public async Task<ActionResult<IEnumerable<Video>>> GetPendingVideos()
        {
            return await _context.Videos
                .Where(v => !v.IsApproved)
                .OrderBy(v => v.DateAdded)
                .ToListAsync();
        }

        [HttpPost]
        [Authorize(Roles = "Адміністратор,Журналіст")]
        public async Task<IActionResult> AddVideo([FromBody] Video dto)
        {
            if (string.IsNullOrWhiteSpace(dto.VideoUrl) || string.IsNullOrWhiteSpace(dto.Title))
            {
                return BadRequest("Заголовок та посилання є обов'язковими.");
            }

            var userRole = User.FindFirstValue(ClaimTypes.Role);
            bool approveImmediately = (userRole == "Адміністратор");

            dto.DateAdded = DateTime.UtcNow;
            dto.IsApproved = approveImmediately;

            _context.Videos.Add(dto);
            await _context.SaveChangesAsync();

            return Ok(dto);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Модератор,Адміністратор")]
        public async Task<IActionResult> ApproveVideo(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null) return NotFound(new { message = "Відео не знайдено" });

            video.IsApproved = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Відео успішно схвалено та опубліковано" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Модератор,Адміністратор")]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null) return NotFound();

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Відео видалено" });
        }
    }
}