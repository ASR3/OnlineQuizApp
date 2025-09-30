using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class UserAnswer
    {
        [Key]
        public int Id { get; set; }
        public int AttemptId { get; set; }
        public UserAttempt Attempt { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public int SelectedOptionId { get; set; }
        public Option SelectedOption { get; set; }
        public bool IsCorrect { get; set; }
    }
}
