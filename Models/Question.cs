using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }
        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }

        [Required]
        public string Text { get; set; }
        public int Marks { get; set; } = 1;
        public string Difficulty { get; set; }

        public List<Option> Options { get; set; }
    }
}
