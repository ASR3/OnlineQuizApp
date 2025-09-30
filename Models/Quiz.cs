using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class Quiz
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public int DurationMinutes { get; set; } // duration in minutes
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Question> Questions { get; set; }
    }
}
