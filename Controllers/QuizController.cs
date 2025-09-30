using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineQuizApp.Models;
using OnlineQuizApp.Models.Data;
using System.Security.Claims;

namespace OnlineQuizApp.Controllers
{
    [Authorize]
    public class QuizController : Controller
    {
        private readonly AppDbContext _db;
        public QuizController(AppDbContext db) { _db = db; }

        [Route("quiz")]
        public async Task<IActionResult> Index()
        {
            var quizzes = await _db.Quizzes.Where(q => q.IsActive).ToListAsync();
            return View(quizzes);
        }

        public async Task<IActionResult> Start(int id)
        {
            var quiz = await _db.Quizzes.Include(q => q.Questions).ThenInclude(qr => qr.Options).FirstOrDefaultAsync(q => q.Id == id);
            if (quiz == null) return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var attempt = new UserAttempt
            {
                QuizId = quiz.Id,
                UserId = userId,
                StartTime = DateTime.UtcNow,
                Status = "InProgress"
            };
            _db.UserAttempts.Add(attempt);
            await _db.SaveChangesAsync();

            // Redirect to question view, showing first question
            return RedirectToAction("Question", new { attemptId = attempt.Id, qIndex = 0 });
        }

        // Show one question at a time
        public async Task<IActionResult> Question(int attemptId, int qIndex)
        {
            var attempt = await _db.UserAttempts.Include(a => a.Quiz).ThenInclude(q => q.Questions).ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(a => a.Id == attemptId);
            if (attempt == null) return NotFound();

            // check timeout
            var endTime = attempt.StartTime.AddMinutes(attempt.Quiz.DurationMinutes);
            if (DateTime.UtcNow >= endTime)
            {
                // time out: finalize
                await FinalizeAttempt(attempt.Id, timedOut: true);
                return RedirectToAction("Result", new { attemptId = attempt.Id });
            }

            if (qIndex < 0 || qIndex >= attempt.Quiz.Questions.Count) return RedirectToAction("Result", new { attemptId = attempt.Id });

            var question = attempt.Quiz.Questions.OrderBy(q => q.Id).ElementAt(qIndex);
            ViewBag.AttemptId = attemptId;
            ViewBag.QuestionIndex = qIndex;
            ViewBag.RemainingSeconds = (int)(endTime - DateTime.UtcNow).TotalSeconds;

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitAnswer(int attemptId, int questionId, int selectedOptionId, int nextIndex = -1, bool submit = false)
        {
            var attempt = await _db.UserAttempts.Include(a => a.Quiz).ThenInclude(q => q.Questions).FirstOrDefaultAsync(a => a.Id == attemptId);
            if (attempt == null) return NotFound();

            var question = await _db.Questions.Include(q => q.Options).FirstOrDefaultAsync(q => q.Id == questionId);
            if (question == null) return NotFound();

            var option = await _db.Options.FindAsync(selectedOptionId);
            var isCorrect = option != null && option.IsCorrect;

            var existing = await _db.UserAnswers.FirstOrDefaultAsync(a => a.AttemptId == attemptId && a.QuestionId == questionId);
            if (existing == null)
            {
                _db.UserAnswers.Add(new UserAnswer { AttemptId = attemptId, QuestionId = questionId, SelectedOptionId = selectedOptionId, IsCorrect = isCorrect });
            }
            else
            {
                existing.SelectedOptionId = selectedOptionId;
                existing.IsCorrect = isCorrect;
            }

            await _db.SaveChangesAsync();

            if (submit)
            {
                await FinalizeAttempt(attemptId, timedOut: false);
                return RedirectToAction("Result", new { attemptId });
            }

            if (nextIndex >= 0)
                return RedirectToAction("Question", new { attemptId, qIndex = nextIndex });

            return RedirectToAction("Question", new { attemptId, qIndex = 0 });
        }

        public async Task<IActionResult> Result(int attemptId)
        {
            var attempt = await _db.UserAttempts.Include(a => a.Answers).ThenInclude(ar => ar.Question).Include(a => a.Quiz).FirstOrDefaultAsync(a => a.Id == attemptId);
            if (attempt == null) return NotFound();
            return View(attempt);
        }

        private async Task FinalizeAttempt(int attemptId, bool timedOut)
        {
            var attempt = await _db.UserAttempts.Include(a => a.Quiz).Include(a => a.Answers).ThenInclude(ar => ar.Question).FirstOrDefaultAsync(a => a.Id == attemptId);
            if (attempt == null) return;

            // compute score
            var answers = await _db.UserAnswers.Where(a => a.AttemptId == attemptId).Include(a => a.Question).ToListAsync();
            int score = 0;
            foreach (var a in answers)
            {
                if (a.IsCorrect) score += a.Question.Marks;
            }

            attempt.Score = score;
            attempt.EndTime = DateTime.UtcNow;
            attempt.Status = timedOut ? "TimedOut" : "Completed";
            await _db.SaveChangesAsync();
        }
    }

}
