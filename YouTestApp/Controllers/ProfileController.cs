using Microsoft.AspNetCore.Mvc;

namespace YouTestApp.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
