using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login/Index
        public IActionResult Index()
        {
            return View();
        }

        // In-memory user list — matches the document's PutValue() pattern
        private List<LoginModel> GetUsers()
        {
            return new List<LoginModel>
            {
                new LoginModel { Id = 1, Username = "admin",          Password = "12345" },
                new LoginModel { Id = 2, Username = "mycodingproject", Password = "myc546" },
                new LoginModel { Id = 3, Username = "my",              Password = "myc" },
            };
        }

        // POST: Login/Verify
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Verify(LoginModel usr)
        {
            if (!ModelState.IsValid)
                return View("Index", usr);

            var users = GetUsers();
            var match = users.FirstOrDefault(u =>
                u.Username!.Equals(usr.Username, StringComparison.OrdinalIgnoreCase) &&
                u.Password!.Equals(usr.Password));

            if (match != null)
            {
                TempData["message"] = $"Login Success for {usr.Username}";
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.message = "Login Failed. Invalid username or password.";
            return View("Index");
        }

        // GET: Logout — just redirect back to login
        public IActionResult Logout()
        {
            TempData.Clear();
            return RedirectToAction("Index");
        }
    }
}
