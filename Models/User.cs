using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public byte[] PasswordHash { get; set; }
        [Required]
        public byte[] PasswordSalt { get; set; }
        [Required]
        public string Role { get; set; } // "Admin" or "User"

        // Navigation
        public List<UserAttempt> Attempts { get; set; }
    }
}
