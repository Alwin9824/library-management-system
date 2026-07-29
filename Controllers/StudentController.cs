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

        // GET: Student?searchTerm=...&page=1
        public async Task<IActionResult> Index(string? searchTerm, int page = 1)
        {
            const int pageSize = 5;

            var query = _context.Students.AsNoTracking();

            // 1. Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(s =>
                    (s.StudentName != null && s.StudentName.ToLower().Contains(term)) ||
                    (s.Email       != null && s.Email.ToLower().Contains(term))       ||
                    (s.Phone       != null && s.Phone.ToLower().Contains(term)));
            }

            // 2. Count total
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // 3. Clamp page
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // 4. Fetch page
            var students = await query
                .OrderBy(s => s.StudentId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 5. Build view model
            var viewModel = new StudentIndexViewModel
            {
                SearchTerm  = searchTerm,
                CurrentPage = page,
                TotalPages  = totalPages,
                PageSize    = pageSize,
                Students    = students
            };

            return View(viewModel);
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
