using Microsoft.AspNetCore.Authorization;
using Projector.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projector.API.Data;
using Projector.API.Models;
using System.Security.Claims;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Projector.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Article>>> GetNews([FromQuery] string? category, [FromQuery] string? tag, [FromQuery] string? search)
        {
            var query = _context.Articles.Where(a => a.IsApproved);

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(a => a.Category == category);
            }
            else
            {
                query = query.Where(a => a.Category != "Блоги");
            }

            if (!string.IsNullOrEmpty(tag))
            {
                query = query.Where(a => a.Tags != null && a.Tags.Contains(tag));
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a =>
                    (a.Title != null && a.Title.Contains(search)) ||
                    (a.PreviewText != null && a.PreviewText.Contains(search)) ||
                    (a.FullText != null && a.FullText.Contains(search)) ||
                    (a.Author != null && a.Author.Contains(search)) ||
                    (a.Tags != null && a.Tags.Contains(search))
                );
            }

            return await query.OrderByDescending(a => a.Date).ToListAsync();
        }
        [HttpGet("tags")]
        public async Task<IActionResult> GetAllTags()
        {
            var tagsList = await _context.Articles
                .Where(a => a.IsApproved && !string.IsNullOrEmpty(a.Tags))
                .Select(a => a.Tags)
                .ToListAsync();

            var uniqueTags = tagsList
                .SelectMany(t => t.Split(','))
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .Distinct()
                .OrderBy(t => t)
                .Take(30)
                .ToList();

            return Ok(uniqueTags);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound(new { message = "Статтю не знайдено" });

            if (article.RequiresSubscription)
            {
                bool hasAccess = false;

                if (User.Identity?.IsAuthenticated == true)
                {
                    var role = User.FindFirstValue(ClaimTypes.Role);

                    if (role == "Адміністратор" || role == "Модератор" || role == "Журналіст")
                    {
                        hasAccess = true;
                    }
                    else
                    {
                        var email = User.FindFirstValue(ClaimTypes.Email);
                        var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
                        if (dbUser != null && dbUser.HasSubscription) hasAccess = true;
                    }
                }

                if (!hasAccess)
                {
                    article.FullText = null;
                }
            }

            return Ok(article);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateArticle([FromBody] CreateArticleDto dto)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            var authorName = dbUser?.Name ?? "Невідомий автор";

            var userRole = User.FindFirstValue(ClaimTypes.Role);
            bool approveImmediately = (userRole == "Адміністратор" || userRole == "Автор" || userRole == "Запрошений автор");

            var article = new Article
            {
                Title = dto.Title,
                PreviewText = dto.PreviewText,
                FullText = dto.FullText,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl ?? "https://via.placeholder.com/800x400",

                Author = authorName,
                Tags = dto.Tags,

                Date = DateTime.UtcNow,
                IsApproved = approveImmediately
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();
            return Ok(article);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Адміністратор,Модератор")]
        public async Task<IActionResult> EditArticle(int id, [FromBody] UpdateArticleDto dto)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound(new { message = "Статтю не знайдено" });

            article.Title = dto.Title;
            article.PreviewText = dto.PreviewText;
            article.FullText = dto.FullText;
            article.ImageUrl = dto.ImageUrl;
            article.RequiresSubscription = dto.RequiresSubscription;

            article.Tags = dto.Tags;

            await _context.SaveChangesAsync();
            return Ok(article);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Адміністратор")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound(new { message = "Статтю не знайдено" });

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Статтю успішно видалено" });
        }

        public class CreateArticleDto
        {
            public string Title { get; set; }
            public string PreviewText { get; set; }
            public string FullText { get; set; }
            public string Category { get; set; }
            public string? ImageUrl { get; set; }
            public string? Tags { get; set; }
        }

        public class UpdateArticleDto
        {
            public string Title { get; set; }
            public string PreviewText { get; set; }
            public string FullText { get; set; }
            public string? ImageUrl { get; set; }
            public bool RequiresSubscription { get; set; }
            public string? Tags { get; set; }
        }
    }
}