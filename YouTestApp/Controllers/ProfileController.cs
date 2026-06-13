using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YouTestApp.Models;
using Microsoft.Data.Sqlite;

namespace YouTestApp.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Удаляем старые NULL-записи через прямой SQL
            var userId = user.Id;
            await _context.Database.ExecuteSqlRawAsync(
                "DELETE FROM UserResults WHERE UserId = {0} AND (ResultDescription IS NULL OR ResultRecommendations IS NULL)",
                userId);

            // Теперь читаем только чистые записи
            var allResults = await _context.UserResults
                .Include(r => r.Test)
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.CompletedAt)
                .ToListAsync();

            var userResults = allResults
                .GroupBy(r => r.TestId)
                .Select(g => g.First())
                .OrderByDescending(r => r.CompletedAt)
                .ToList();

            // Подсчёт категорий
            var categoryCounts = new Dictionary<string, int>
            {
                ["inner"] = 0,
                ["style"] = 0,
                ["people"] = 0,
                ["hobby"] = 0,
                ["totem"] = 0,
                ["place"] = 0
            };

            foreach (var result in userResults)
            {
                if (categoryCounts.ContainsKey(result.Category))
                    categoryCounts[result.Category]++;
            }

            var radarData = new
            {
                ВнутреннийМир = Math.Min(100, categoryCounts["inner"] * 20),
                Стиль = Math.Min(100, categoryCounts["style"] * 20),
                ЯИДругие = Math.Min(100, categoryCounts["people"] * 20),
                МоиУвлечения = Math.Min(100, categoryCounts["hobby"] * 20),
                МоиСходства = Math.Min(100, categoryCounts["totem"] * 20),
                МестоСилы = Math.Min(100, categoryCounts["place"] * 20)
            };

            ViewBag.RadarData = radarData;
            ViewBag.UserEmail = userEmail;
            return View(userResults);
        }
    }
}