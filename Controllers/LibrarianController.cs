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

        // GET: Librarian?search=
        public async Task<IActionResult> Index(string? search)
        {
            ViewData["Search"] = search;
            var query = _context.Librarians.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(l =>
                    l.Name!.ToLower().Contains(term) ||
                    l.Phone!.ToLower().Contains(term));
            }

            return View(await query.ToListAsync());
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
