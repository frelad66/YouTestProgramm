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
            // Инициализируем пустой список баллов
            HttpContext.Session.Set("ScoresList", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new List<int>()));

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

            // 👇 ЭТИ ДВЕ СТРОКИ ДОЛЖНЫ БЫТЬ
            ViewBag.CurrentIndex = currentIndex;
            ViewBag.TotalQuestions = questionIds.Count;

            return View(question);
        }

        // Обработка ответа
        [HttpPost]
        public async Task<IActionResult> Answer(int answerId)
        {
            // Получаем ответ из базы, чтобы узнать его баллы
            var answer = await _context.Answers.FindAsync(answerId);
            if (answer == null) return NotFound();

            // Получаем текущий список баллов из сессии
            var scoresJson = HttpContext.Session.Get("ScoresList");
            List<int> scores = new List<int>();
            if (scoresJson != null)
            {
                scores = System.Text.Json.JsonSerializer.Deserialize<List<int>>(scoresJson);
            }

            // Добавляем балл за текущий ответ
            scores.Add(answer.Points);

            // Сохраняем обратно в сессию
            HttpContext.Session.Set("ScoresList", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(scores));

            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
            currentIndex++;
            HttpContext.Session.SetInt32("CurrentQuestion", currentIndex);

            return RedirectToAction("Question");
        }

        // Показать результат
        public async Task<IActionResult> Result()
        {
            var testId = HttpContext.Session.GetInt32("TestId");
            var test = await _context.Tests.FindAsync(testId);

            // Получаем список баллов пользователя из сессии
            var scoresJson = HttpContext.Session.Get("ScoresList");
            List<int> scores = new List<int>();
            if (scoresJson != null)
            {
                scores = System.Text.Json.JsonSerializer.Deserialize<List<int>>(scoresJson);
            }

            // Находим балл, который встречается чаще всего (преобладающий)
            int dominantScore = scores
                .GroupBy(s => s)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            // Ищем правило в базе данных для этого балла
            var rule = await _context.ResultRules
                .Where(r => r.TestId == testId && dominantScore >= r.MinScore && dominantScore <= r.MaxScore)
                .FirstOrDefaultAsync();

            if (rule == null)
            {
                // Если правило не найдено — стандартный ответ
                ViewBag.ResultTitle = "Ваш результат";
                ViewBag.ResultDescription = $"Преобладающий балл: {dominantScore}";
                ViewBag.Recommendations = "Добавьте правила для этого теста в админ-панели ResultRules.";
                ViewBag.Icon = "📊";
            }
            else
            {
                ViewBag.ResultTitle = rule.Title;
                ViewBag.ResultDescription = rule.Description;
                ViewBag.Recommendations = rule.Recommendations;
                ViewBag.Icon = rule.Icon;
            }

            ViewBag.TestName = test?.Name;

            // Очищаем сессию
            HttpContext.Session.Clear();

            return View();
        }
    }
}