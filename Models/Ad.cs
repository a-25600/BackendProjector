using System;

namespace Projector.API.Models
{
    public class Ad
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string ImageUrl { get; set; }
        public string TargetUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}