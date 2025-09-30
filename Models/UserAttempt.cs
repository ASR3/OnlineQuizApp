using System.ComponentModel.DataAnnotations;

namespace OnlineQuizApp.Models
{
    public class UserAttempt
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int QuizId { get; set; }
        public Quiz Quiz { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int Score { get; set; }
        public string Status { get; set; } // InProgress, Completed, TimedOut

        public List<UserAnswer> Answers { get; set; }
    }
}
