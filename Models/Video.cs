using System;

namespace Projector.API.Models
{
    public class Video
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string VideoUrl { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        public bool IsApproved { get; set; } = false;
    }
}