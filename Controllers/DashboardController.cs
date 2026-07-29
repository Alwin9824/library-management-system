using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryContext _context;

        public DashboardController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Dashboard
        public async Task<IActionResult> Index()
        {
            var model = new DashboardModel
            {
                TotalStudents      = await _context.Students.CountAsync(),
                TotalBooks         = await _context.Books.CountAsync(),
                TotalLibrarians    = await _context.Librarians.CountAsync(),
                TotalBorrowings    = await _context.BorrowRecords
                                           .CountAsync(b => b.ReturnDate == null),
                TotalPublications  = await _context.Publications.CountAsync()
            };

            return View(model);
        }
    }
}
