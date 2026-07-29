using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home/Index
        public IActionResult Index()
        {
            return View();
        }
    }
}
