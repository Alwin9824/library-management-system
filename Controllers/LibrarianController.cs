using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class LibrarianController : Controller
    {
        private readonly LibraryContext _context;

        public LibrarianController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Librarian?searchTerm=...&page=1
        public async Task<IActionResult> Index(string? searchTerm, int page = 1)
        {
            const int pageSize = 5;

            var query = _context.Librarians.AsNoTracking();

            // 1. Apply search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(l =>
                    (l.Name  != null && l.Name.ToLower().Contains(term)) ||
                    (l.Phone != null && l.Phone.ToLower().Contains(term)));
            }

            // 2. Count total
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // 3. Clamp page
            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            // 4. Fetch page
            var librarians = await query
                .OrderBy(l => l.LibrarianId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 5. Build view model
            var viewModel = new LibrarianIndexViewModel
            {
                SearchTerm  = searchTerm,
                CurrentPage = page,
                TotalPages  = totalPages,
                PageSize    = pageSize,
                Librarians  = librarians
            };

            return View(viewModel);
        }

        // GET: Librarian/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Librarian/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LibrarianModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Librarians.Add(model);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Librarian '{model.Name}' added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Librarian/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var librarian = await _context.Librarians.FindAsync(id);
            if (librarian == null)
            {
                TempData["ErrorMessage"] = $"No librarian found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(librarian);
        }

        // POST: Librarian/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LibrarianModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existing = await _context.Librarians.FindAsync(model.LibrarianId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Librarian not found.";
                return RedirectToAction(nameof(Index));
            }

            existing.Name  = model.Name;
            existing.Age   = model.Age;
            existing.Phone = model.Phone;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Librarian '{model.Name}' updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Librarian/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var librarian = await _context.Librarians.FindAsync(id);
            if (librarian == null)
            {
                TempData["ErrorMessage"] = $"No librarian found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }

            _context.Librarians.Remove(librarian);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Librarian '{librarian.Name}' deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
