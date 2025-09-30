using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineQuizApp.Models;
using OnlineQuizApp.Models.Data;

namespace OnlineQuizApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var quizzes = _db.Quizzes.Include(q => q.Questions).ToList();
            return View(quizzes); // <-- passing the list
        }

        // Create Quiz
        public IActionResult CreateQuiz() => View();

        [HttpPost]
        public async Task<IActionResult> CreateQuiz(Quiz quiz)
        {
            if (!ModelState.IsValid) return View(quiz);
            _db.Quizzes.Add(quiz);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> EditQuiz(int id)
        {
            var quiz = await _db.Quizzes.FindAsync(id);
            if (quiz == null) return NotFound();
            return View(quiz);
        }

        [HttpPost]
        public async Task<IActionResult> EditQuiz(Quiz quiz)
        {
            if (!ModelState.IsValid) return View(quiz);
            _db.Quizzes.Update(quiz);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteQuiz(int id)
        {
            var quiz = await _db.Quizzes.FindAsync(id);
            if (quiz == null) return NotFound();
            _db.Quizzes.Remove(quiz);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Questions management and options - simplified endpoints
        public async Task<IActionResult> Questions(int quizId)
        {
            var quiz = await _db.Quizzes.Include(q => q.Questions).ThenInclude(qr => qr.Options).FirstOrDefaultAsync(q => q.Id == quizId);
            if (quiz == null) return NotFound();
            return View(quiz);
        }

        public IActionResult CreateQuestion(int quizId)
        {
            ViewBag.QuizId = quizId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion(Question question, List<string> optionTexts, int correctIndex)
        {
            if (!ModelState.IsValid) return View(question);
            _db.Questions.Add(question);
            await _db.SaveChangesAsync();

            for (int i = 0; i < optionTexts.Count; i++)
            {
                var opt = new Option { QuestionId = question.Id, Text = optionTexts[i], IsCorrect = (i == correctIndex) };
                _db.Options.Add(opt);
            }
            await _db.SaveChangesAsync();
            return RedirectToAction("Questions", new { quizId = question.QuizId });
        }

        // ... Edit/Delete question & option endpoints would be similar - omitted for brevity
    }

}
