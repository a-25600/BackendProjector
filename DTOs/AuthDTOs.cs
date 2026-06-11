using System.ComponentModel.DataAnnotations;

namespace Projector.API.DTOs
{
    public class RegisterDto
    {
        [Required] public string Name { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Password { get; set; }
        public string RequestedRole { get; set; } = "Зареєстрований";
    }

    public class LoginDto
    {
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Password { get; set; }
    }
}