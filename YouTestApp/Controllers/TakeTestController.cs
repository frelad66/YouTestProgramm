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

        public async Task<IActionResult> Index()
        {
            var tests = await _context.Tests.ToListAsync();
            return View(tests);
        }

        public async Task<IActionResult> Start(int id)
        {
            var test = await _context.Tests.FindAsync(id);
            if (test == null) return NotFound();

            var questions = await _context.Questions
                .Where(q => q.TestId == id)
                .ToListAsync();

            if (!questions.Any()) return Content("В этом тесте нет вопросов.");

            HttpContext.Session.SetInt32("TestId", id);
            HttpContext.Session.SetInt32("CurrentQuestion", 0);
            HttpContext.Session.SetInt32("TotalScore", 0);

            var questionIds = questions.Select(q => q.Id).ToList();
            HttpContext.Session.Set("QuestionIds", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(questionIds));
            
            HttpContext.Session.Set("ScoresList", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new List<int>()));

            return RedirectToAction("Question");
        }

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

            ViewBag.CurrentIndex = currentIndex;
            ViewBag.TotalQuestions = questionIds.Count;

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> Answer(int answerId)
        {
            var answer = await _context.Answers.FindAsync(answerId);
            if (answer == null) return NotFound();

            var scoresJson = HttpContext.Session.Get("ScoresList");
            List<int> scores = new List<int>();
            if (scoresJson != null)
            {
                scores = System.Text.Json.JsonSerializer.Deserialize<List<int>>(scoresJson);
            }

            scores.Add(answer.Points);

            HttpContext.Session.Set("ScoresList", System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(scores));

            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
            currentIndex++;
            HttpContext.Session.SetInt32("CurrentQuestion", currentIndex);

            return RedirectToAction("Question");
        }

        public async Task<IActionResult> Result()
        {
            var testId = HttpContext.Session.GetInt32("TestId");
            var test = await _context.Tests.FindAsync(testId);

            var scoresJson = HttpContext.Session.Get("ScoresList");
            List<int> scores = new List<int>();
            if (scoresJson != null)
            {
                scores = System.Text.Json.JsonSerializer.Deserialize<List<int>>(scoresJson);
            }

            int dominantScore = scores
                .GroupBy(s => s)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            var rule = await _context.ResultRules
                .Where(r => r.TestId == testId && dominantScore >= r.MinScore && dominantScore <= r.MaxScore)
                .FirstOrDefaultAsync();

            if (rule == null)
            {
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

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                var userEmail = HttpContext.Session.GetString("UserEmail");
                if (!string.IsNullOrEmpty(userEmail))
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                    if (user != null)
                    {
                        userId = user.Id;
                    }
                }
            }

            if (userId != null)
            {
                var userResult = new UserResult
                {
                    UserId = userId.Value,
                    TestId = testId.Value,
                    ResultTitle = rule?.Title ?? "Неопределён",
                    ResultDescription = rule?.Description ?? "",
                    ResultRecommendations = rule?.Recommendations ?? "",
                    Category = test?.Category ?? "other",
                    CompletedAt = DateTime.Now
                };
                _context.UserResults.Add(userResult);
                await _context.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"Сохранён результат: {userResult.ResultTitle} для теста {test?.Name}");
            }

            HttpContext.Session.Remove("TestId");
            HttpContext.Session.Remove("CurrentQuestion");
            HttpContext.Session.Remove("QuestionIds");
            HttpContext.Session.Remove("ScoresList");

            return View();
        }
    }
}