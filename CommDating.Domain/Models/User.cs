using CommDating.Domain.Models.Enums;

namespace CommDating.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Description { get; set; } = null;
        public DateTime BirthDate { get; set; }
        public int CommunismLevel { get; set; } = 0;
        public string? CommunismType { get; set; } = null;
        public string? ProfileImageUrl { get; set; } = null;

        public Roles? Role { get; set; } = Roles.User;
    }
}
