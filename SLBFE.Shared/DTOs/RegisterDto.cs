using System.ComponentModel.DataAnnotations;
using SLBFE.Shared.Enums;

namespace SLBFE.Shared.DTOs
{
    public class RegisterDto
    {
        [Required]
        public UserRole Role { get; set; }

        public string? NationalId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain uppercase, lowercase, and number")]
        public string Password { get; set; } = string.Empty;

        public string? Affiliation { get; set; }
    }
}