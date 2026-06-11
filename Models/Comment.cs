using System;
using System.ComponentModel.DataAnnotations;

namespace Projector.API.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public int ArticleId { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public string Text { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}