using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YouTestApp.Models;

namespace YouTestApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Страница регистрации
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Обработка регистрации
        [HttpPost]
        public async Task<IActionResult> Register(User user, string confirmPassword)
        {
            // Проверка совпадения паролей
            if (user.Password != confirmPassword)
            {
                ViewBag.Error = "Пароли не совпадают";
                return View(user);
            }

            // Проверка, существует ли пользователь с таким email
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser != null)
            {
                ViewBag.Error = "Пользователь с таким email уже зарегистрирован";
                return View(user);
            }

            // Сохраняем пользователя
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Автоматически входим после регистрации
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index", "Home");
        }

        // Страница входа
        [HttpGet]
        public IActionResult Login()
        {
            // Если пользователь уже вошёл — отправляем на главную
            if (HttpContext.Session.GetString("UserId") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // Обработка входа
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Неверный email";
                return View();
            }

            // ПРОВЕРКА: выводим Id пользователя
            System.Diagnostics.Debug.WriteLine($"Id пользователя: {user.Id}");

            // Сохраняем в сессию
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);

            // ПРОВЕРКА: выводим все ключи сессии
            System.Diagnostics.Debug.WriteLine("=== ВСЕ КЛЮЧИ СЕССИИ ===");
            foreach (var key in HttpContext.Session.Keys)
            {
                System.Diagnostics.Debug.WriteLine($"{key} = {HttpContext.Session.GetString(key)}");
            }

            // Перенаправляем на главную
            return RedirectToAction("Index", "Home");
        }

        // Выход
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}