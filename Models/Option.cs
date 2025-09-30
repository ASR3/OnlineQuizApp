using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class Option
    {
        [Key]
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        [Required]
        public string Text { get; set; }
        public bool IsCorrect { get; set; }
    }
}
