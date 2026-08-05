using System.ComponentModel.DataAnnotations;

namespace PayrollSystem.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; }
        public bool IsActive { get; set; }
    }

    public class LoginModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
    }

    public class RegisterModel
    {
        [Required]
        public string? FullName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string? Password { get; set; }

        public string Role { get; set; } = "Employee";
    }

    public class AuthResponse
    {
        public string? Token { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public DateTime Expiry { get; set; }
    }
}