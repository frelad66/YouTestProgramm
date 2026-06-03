using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YouTestApp.Models;

namespace YouTestApp.Controllers
{
    public class TakeTestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TakeTestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Список всех тестов для пользователя
        public async Task<IActionResult> Index()
        {
            var tests = await _context.Tests.ToListAsync();
            return View(tests);
        }

        // Начать тест
        public async Task<IActionResult> Start(int id)
        {
            var test = await _context.Tests.FindAsync(id);
            if (test == null) return NotFound();

            var questions = await _context.Questions
                .Where(q => q.TestId == id)
                .ToListAsync();

            if (!questions.Any()) return Content("В этом тесте нет вопросов.");

            // Сохраняем в сессии
            HttpContext.Session.SetInt32("TestId", id);
            HttpContext.Session.SetInt32("CurrentQuestion", 0);
            HttpContext.Session.SetInt32("TotalScore", 0);

            var questionIds = questions.Select(q => q.Id).ToList();
            HttpContext.Session.Set("QuestionIds", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(questionIds));

            return RedirectToAction("Question");
        }

        // Показать текущий вопрос
        public async Task<IActionResult> Question()
        {
            var testId = HttpContext.Session.GetInt32("TestId");
            if (testId == null) return RedirectToAction("Index");

            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
            var questionIdsJson = HttpContext.Session.Get("QuestionIds");

            if (questionIdsJson == null) return RedirectToAction("Index");

            var questionIds = System.Text.Json.JsonSerializer.Deserialize<List<int>>(questionIdsJson);

            if (currentIndex >= questionIds.Count)
            {
                return RedirectToAction("Result");
            }

            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == questionIds[currentIndex]);

            if (question == null) return NotFound();

            return View(question);
        }

        // Обработка ответа
        [HttpPost]
        public async Task<IActionResult> Answer(int answerId, int points)
        {
            var currentScore = HttpContext.Session.GetInt32("TotalScore") ?? 0;
            currentScore += points;
            HttpContext.Session.SetInt32("TotalScore", currentScore);

            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
            currentIndex++;
            HttpContext.Session.SetInt32("CurrentQuestion", currentIndex);

            return RedirectToAction("Question");
        }

        // Показать результат
        public async Task<IActionResult> Result()
        {
            var totalScore = HttpContext.Session.GetInt32("TotalScore") ?? 0;
            var testId = HttpContext.Session.GetInt32("TestId");

            var test = await _context.Tests.FindAsync(testId);

            ViewBag.Score = totalScore;
            ViewBag.TestName = test?.Name;

            // Очищаем сессию
            HttpContext.Session.Clear();

            return View();
        }
    }
}