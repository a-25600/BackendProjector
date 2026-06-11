using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PollsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("active")]
        public async Task<ActionResult<object>> GetActivePoll([FromQuery] int? articleId)
        {
            Poll poll = null;

            if (articleId.HasValue)
            {
                poll = await _context.Polls
                    .Include(p => p.Options)
                    .FirstOrDefaultAsync(p => p.IsActive && p.ArticleId == articleId.Value);
            }

            if (poll == null)
            {
                poll = await _context.Polls
                    .Include(p => p.Options)
                    .FirstOrDefaultAsync(p => p.IsActive && p.ArticleId == null);
            }

            if (poll == null) return NotFound(new { message = "Активних опитувань немає" });

            var totalVotes = poll.Options.Sum(o => o.Votes);

            return Ok(new
            {
                poll.Id,
                poll.Question,
                TotalVotes = totalVotes,
                Options = poll.Options.Select(o => new { o.Id, o.Text, o.Votes })
            });
        }

        [HttpPost("vote/{optionId}")]
        public async Task<IActionResult> Vote(int optionId)
        {
            var option = await _context.PollOptions.FindAsync(optionId);
            if (option == null) return NotFound(new { message = "Варіант не знайдено" });

            option.Votes++;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Голос враховано!" });
        }

        [HttpPost]
        [Authorize(Roles = "Модератор,Адміністратор")]
        public async Task<IActionResult> CreatePoll([FromBody] CreatePollDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Question) || dto.Options == null || dto.Options.Count < 2)
            {
                return BadRequest(new { message = "Мінімум 2 варіанти відповідей" });
            }

            var activePolls = await _context.Polls
                .Where(p => p.IsActive && p.ArticleId == dto.ArticleId)
                .ToListAsync();

            foreach (var p in activePolls) p.IsActive = false;

            var newPoll = new Poll
            {
                Question = dto.Question,
                ArticleId = dto.ArticleId,
                IsActive = true,
                Options = dto.Options
                    .Where(opt => !string.IsNullOrWhiteSpace(opt))
                    .Select(opt => new PollOption { Text = opt, Votes = 0 })
                    .ToList()
            };

            _context.Polls.Add(newPoll);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Опитування успішно запущено!" });
        }
    }

    public class CreatePollDto
    {
        public string Question { get; set; }
        public int? ArticleId { get; set; }
        public List<string> Options { get; set; }
    }
}