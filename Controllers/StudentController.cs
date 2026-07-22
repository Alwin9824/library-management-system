using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly LibraryContext _context;

        public StudentController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Student?search=
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search;
            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.StudentName!.ToLower().Contains(term) ||
                    s.Email!.ToLower().Contains(term) ||
                    s.Phone!.ToLower().Contains(term));
            }

            return View(await query.ToListAsync());
        }

        // GET: Student/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Students.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Student '{model.StudentName}' added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Student/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = $"No student found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // POST: Student/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = await _context.Students.FindAsync(model.StudentId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            existing.StudentName = model.StudentName;
            existing.Email       = model.Email;
            existing.Phone       = model.Phone;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Student '{model.StudentName}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Student/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                TempData["ErrorMessage"] = $"No student found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Student '{student.StudentName}' deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
