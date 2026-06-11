using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using Projector.API.Models;
using Projector.API.Data;

namespace Projector.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAds()
        {
            var ads = await _context.Ads
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return Ok(ads);
        }

        [HttpGet]
        [Authorize(Roles = "Адміністратор")]
        public async Task<IActionResult> GetAllAds()
        {
            var ads = await _context.Ads
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
            return Ok(ads);
        }

        [HttpPost]
        [Authorize(Roles = "Адміністратор")]
        public async Task<IActionResult> CreateAd([FromBody] Ad ad)
        {
            _context.Ads.Add(ad);
            await _context.SaveChangesAsync();
            return Ok(ad);
        }

        [HttpPut("{id}/toggle")]
        [Authorize(Roles = "Адміністратор")]
        public async Task<IActionResult> ToggleAd(int id)
        {
            var ad = await _context.Ads.FindAsync(id);
            if (ad == null) return NotFound();

            ad.IsActive = !ad.IsActive;
            await _context.SaveChangesAsync();
            return Ok(ad);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Адміністратор")]
        public async Task<IActionResult> DeleteAd(int id)
        {
            var ad = await _context.Ads.FindAsync(id);
            if (ad == null) return NotFound();

            _context.Ads.Remove(ad);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}