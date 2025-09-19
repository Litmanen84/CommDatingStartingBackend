using CommDating.API.Middlewares;
using System.ComponentModel.DataAnnotations;

namespace CommDating.API.DTOs
{
    public class RegisterFormDTO
    {
        [Required(ErrorMessage = "Username is required.")]
        [MinLength(2, ErrorMessage = "Username must be at least 2 characters long.")]
        [StringLength(50, ErrorMessage = "Username cannot be longer than 50 characters.")]
        public string Username { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(50, ErrorMessage = "Email cannot be longer than 50 characters.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage = "Birthdate is required.")]
        [MinimumAge(18, ErrorMessage = "You must be at least 18 years old to register.")]
        public DateTime BirthDate { get; set; }
        [Range(0, 5, ErrorMessage = "Communism level must be between 0 and 5.")]
        [Required(ErrorMessage = "Communism level is required.")]
        public int CommunismLevel { get; set; } = 0;
        [StringLength(20, ErrorMessage = "Communism type cannot be longer than 20 characters.")]
        public string? CommunismType { get; set; } = null;
    }

    public class LoginFormDTO
    {
        [Required]
        public required string Username { get; set; }

        [Required]
        public required string Password { get; set; }
    }

    public class TokenResponse
    {
        public required string Token { get; set; }
    }
}
