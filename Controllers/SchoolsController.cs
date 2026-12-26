using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class SchoolsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SchoolsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? keyword, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.Schools
                .Include(s => s.Faculties)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(s => s.Code.Contains(keyword) || s.Name.Contains(keyword));
            }

            ViewBag.Keyword = keyword;
            return View(await PaginatedList<School>.CreateAsync(query.OrderBy(s => s.Code), page, pageSize));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var school = await _context.Schools
                .Include(s => s.Faculties)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
            if (school == null) return NotFound();

            return View(school);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,Address")] School school)
        {
            if (await _context.Schools.AnyAsync(s => s.Code == school.Code))
                ModelState.AddModelError(nameof(School.Code), "Mã trường đã tồn tại");

            if (!ModelState.IsValid) return View(school);

            _context.Add(school);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm trường {school.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var school = await _context.Schools.FindAsync(id);
            if (school == null) return NotFound();

            return View(school);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,Address")] School school)
        {
            if (id != school.Id) return NotFound();

            if (await _context.Schools.AnyAsync(s => s.Code == school.Code && s.Id != school.Id))
                ModelState.AddModelError(nameof(School.Code), "Mã trường đã tồn tại");

            if (!ModelState.IsValid) return View(school);

            try
            {
                _context.Update(school);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Schools.AnyAsync(s => s.Id == school.Id)) return NotFound();
                throw;
            }

            TempData["Success"] = $"Đã cập nhật trường {school.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var school = await _context.Schools
                .Include(s => s.Faculties)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
            if (school == null) return NotFound();

            return View(school);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var school = await _context.Schools
                .Include(s => s.Faculties)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (school == null) return NotFound();

            if (school.Faculties.Any())
            {
                TempData["Error"] = $"Không thể xóa trường {school.Name} vì vẫn còn {school.Faculties.Count} khoa";
                return RedirectToAction(nameof(Index));
            }

            _context.Schools.Remove(school);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa trường {school.Name}";
            return RedirectToAction(nameof(Index));
        }
    }
}
