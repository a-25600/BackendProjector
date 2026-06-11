using System;
using System.ComponentModel.DataAnnotations;

namespace Projector.API.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string PreviewText { get; set; }
        public string FullText { get; set; }
        public string Category { get; set; }
        public string? Author { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool IsApproved { get; set; } = false;
        public bool RequiresSubscription { get; set; } = false;
        public string? Tags { get; set; }
    }
}