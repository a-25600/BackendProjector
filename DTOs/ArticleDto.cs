using System.ComponentModel.DataAnnotations;

namespace Projector.API.DTOs
{
    public class CreateArticleDto
    {
        [Required] public string Title { get; set; }
        [Required] public string PreviewText { get; set; }
        [Required] public string FullText { get; set; }
        [Required] public string Category { get; set; }
        public string? ImageUrl { get; set; }
    }
}