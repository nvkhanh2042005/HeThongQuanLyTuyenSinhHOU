using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class FacultiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FacultiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? schoolId, string? keyword, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.Faculties
                .Include(f => f.School)
                .Include(f => f.Majors)
                .AsNoTracking();

            if (schoolId.HasValue)
                query = query.Where(f => f.SchoolId == schoolId);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(f => f.Code.Contains(keyword) || f.Name.Contains(keyword));
            }

            ViewBag.SchoolId = new SelectList(
                await _context.Schools.OrderBy(s => s.Name).ToListAsync(), "Id", "Name", schoolId);
            ViewBag.Keyword = keyword;

            var ordered = query.OrderBy(f => f.School!.Name).ThenBy(f => f.Code);
            return View(await PaginatedList<Faculty>.CreateAsync(ordered, page, pageSize));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var faculty = await _context.Faculties
                .Include(f => f.School)
                .Include(f => f.Majors)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
            if (faculty == null) return NotFound();

            return View(faculty);
        }

        public async Task<IActionResult> Create(int? schoolId)
        {
            await LoadSchoolsAsync(schoolId);
            return View(new Faculty { SchoolId = schoolId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,SchoolId")] Faculty faculty)
        {
            await ValidateAsync(faculty);

            if (!ModelState.IsValid)
            {
                await LoadSchoolsAsync(faculty.SchoolId);
                return View(faculty);
            }

            _context.Add(faculty);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm khoa {faculty.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var faculty = await _context.Faculties.FindAsync(id);
            if (faculty == null) return NotFound();

            await LoadSchoolsAsync(faculty.SchoolId);
            return View(faculty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,SchoolId")] Faculty faculty)
        {
            if (id != faculty.Id) return NotFound();

            await ValidateAsync(faculty);

            if (!ModelState.IsValid)
            {
                await LoadSchoolsAsync(faculty.SchoolId);
                return View(faculty);
            }

            try
            {
                _context.Update(faculty);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Faculties.AnyAsync(f => f.Id == faculty.Id)) return NotFound();
                throw;
            }

            TempData["Success"] = $"Đã cập nhật khoa {faculty.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var faculty = await _context.Faculties
                .Include(f => f.School)
                .Include(f => f.Majors)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
            if (faculty == null) return NotFound();

            return View(faculty);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var faculty = await _context.Faculties
                .Include(f => f.Majors)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (faculty == null) return NotFound();

            if (faculty.Majors.Any())
            {
                TempData["Error"] = $"Không thể xóa khoa {faculty.Name} vì vẫn còn {faculty.Majors.Count} ngành";
                return RedirectToAction(nameof(Index));
            }

            _context.Faculties.Remove(faculty);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa khoa {faculty.Name}";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Faculty faculty)
        {
            if (!await _context.Schools.AnyAsync(s => s.Id == faculty.SchoolId))
                ModelState.AddModelError(nameof(Faculty.SchoolId), "Vui lòng chọn trường");

            if (await _context.Faculties.AnyAsync(f => f.Code == faculty.Code && f.Id != faculty.Id))
                ModelState.AddModelError(nameof(Faculty.Code), "Mã khoa đã tồn tại");
        }

        private async Task LoadSchoolsAsync(int? selectedId)
        {
            ViewBag.SchoolId = new SelectList(
                await _context.Schools.OrderBy(s => s.Name).ToListAsync(), "Id", "Name", selectedId);
        }
    }
}
