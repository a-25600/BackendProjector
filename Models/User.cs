using System.ComponentModel.DataAnnotations;

namespace Projector.API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Зареєстрований";
        public bool IsApproved { get; set; } = false;

        public string? RequestedRole { get; set; }

        public bool HasSubscription { get; set; } = false;
        public bool EmailNotifications { get; set; } = true;
        public bool SmartBandMode { get; set; } = false;
        public string? AvatarUrl { get; set; }
    }
}