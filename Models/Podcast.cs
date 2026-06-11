using System;

namespace Projector.API.Models
{
    public class Podcast
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AudioUrl { get; set; }
        public string? ImageUrl { get; set; }
        public string Author { get; set; }
        public string? Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsApproved { get; set; }
    }
}