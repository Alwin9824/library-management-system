using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class PublicationsController : Controller
    {
        private readonly LibraryContext _context;

        public PublicationsController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Publications/Index/Newspaper  or  Publications/Index/Magazine
        public async Task<IActionResult> Index(string type, string? searchString, int pageNumber = 1)
        {
            if (string.IsNullOrEmpty(type))
                return BadRequest();

            if (!Enum.TryParse(type, true, out PublicationType pubType))
                return NotFound();

            ViewData["CurrentType"]   = type;
            ViewData["CurrentFilter"] = searchString;

            const int pageSize = 5;

            var items = _context.Publications
                .Where(p => p.Type == pubType)
                .AsQueryable();

            // 1. Search
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim().ToLower();
                items = items.Where(p =>
                    (p.Title     != null && p.Title.ToLower().Contains(term)) ||
                    (p.Publisher != null && p.Publisher.ToLower().Contains(term)));
            }

            // 2. Pagination
            int totalItems = await items.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (pageNumber < 1) pageNumber = 1;
            if (totalPages > 0 && pageNumber > totalPages) pageNumber = totalPages;

            var paginatedList = await items
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["PageNumber"] = pageNumber;
            ViewData["TotalPages"] = totalPages;

            return View(paginatedList);
        }

        // GET: Publications/Create?type=Newspaper
        public IActionResult Create(string type)
        {
            ViewData["CurrentType"] = type;
            return View();
        }

        // POST: Publications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Publisher,PublishedDate,Type")] Publication publication)
        {
            if (ModelState.IsValid)
            {
                _context.Add(publication);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"'{publication.Title}' added successfully.";
                return RedirectToAction(nameof(Index),
                    new { type = publication.Type.ToString() });
            }
            ViewData["CurrentType"] = publication.Type.ToString();
            return View(publication);
        }

        // GET: Publications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null) return NotFound();
            ViewData["CurrentType"] = publication.Type.ToString();
            return View(publication);
        }

        // POST: Publications/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Title,Publisher,PublishedDate,Type,IsAvailable")] Publication publication)
        {
            if (id != publication.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(publication);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"'{publication.Title}' updated successfully.";
                return RedirectToAction(nameof(Index),
                    new { type = publication.Type.ToString() });
            }
            ViewData["CurrentType"] = publication.Type.ToString();
            return View(publication);
        }

        // GET: Publications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var publication = await _context.Publications
                .FirstOrDefaultAsync(m => m.Id == id);
            if (publication == null) return NotFound();
            return View(publication);
        }

        // POST: Publications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            string redirectType = "Newspaper";
            if (publication != null)
            {
                redirectType = publication.Type.ToString();
                _context.Publications.Remove(publication);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"'{publication.Title}' deleted successfully.";
            }
            return RedirectToAction(nameof(Index), new { type = redirectType });
        }
    }
}
