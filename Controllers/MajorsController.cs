using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class MajorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MajorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? schoolId, int? facultyId, string? keyword, int page = 1)
        {
            const int pageSize = 10;

            var query = _context.Majors
                .Include(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(m => m.SubjectGroups)
                .AsNoTracking();

            if (facultyId.HasValue)
                query = query.Where(m => m.FacultyId == facultyId);
            else if (schoolId.HasValue)
                query = query.Where(m => m.Faculty!.SchoolId == schoolId);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(m => m.Code.Contains(keyword) || m.Name.Contains(keyword));
            }

            await LoadSchoolAndFacultyAsync(schoolId, facultyId);
            ViewBag.Keyword = keyword;
            return View(await PaginatedList<Major>.CreateAsync(query.OrderBy(m => m.Code), page, pageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Faculties(int? schoolId)
        {
            var faculties = await GetFacultyOptionsAsync(schoolId);
            return Json(faculties.Select(f => new { id = f.Value, name = f.Text }));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var major = await _context.Majors
                .Include(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(m => m.SubjectGroups)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            return View(major);
        }

        public async Task<IActionResult> Create(int? facultyId)
        {
            await LoadFormDataAsync(facultyId, Array.Empty<int>());
            return View(new Major { FacultyId = facultyId ?? 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Code,Name,FacultyId,Quota,MinScore")] Major major, int[] subjectGroupIds)
        {
            await ValidateAsync(major, subjectGroupIds);

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(major.FacultyId, subjectGroupIds);
                return View(major);
            }

            major.SubjectGroups = await _context.SubjectGroups
                .Where(g => subjectGroupIds.Contains(g.Id))
                .ToListAsync();

            _context.Add(major);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm ngành {major.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var major = await _context.Majors
                .Include(m => m.SubjectGroups)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            await LoadFormDataAsync(major.FacultyId, major.SubjectGroups.Select(g => g.Id).ToArray());
            return View(major);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, [Bind("Id,Code,Name,FacultyId,Quota,MinScore")] Major input, int[] subjectGroupIds)
        {
            if (id != input.Id) return NotFound();

            await ValidateAsync(input, subjectGroupIds);

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(input.FacultyId, subjectGroupIds);
                return View(input);
            }

            var major = await _context.Majors
                .Include(m => m.SubjectGroups)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            major.Code = input.Code;
            major.Name = input.Name;
            major.FacultyId = input.FacultyId;
            major.Quota = input.Quota;
            major.MinScore = input.MinScore;

            major.SubjectGroups.Clear();
            foreach (var group in await _context.SubjectGroups
                         .Where(g => subjectGroupIds.Contains(g.Id)).ToListAsync())
            {
                major.SubjectGroups.Add(group);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật ngành {major.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var major = await _context.Majors
                .Include(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(m => m.Applications)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            return View(major);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var major = await _context.Majors
                .Include(m => m.Applications)
                .Include(m => m.SubjectGroups)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (major == null) return NotFound();

            if (major.Applications.Any())
            {
                TempData["Error"] = $"Không thể xóa ngành {major.Name} vì đã có {major.Applications.Count} nguyện vọng đăng ký";
                return RedirectToAction(nameof(Index));
            }

            _context.Majors.Remove(major);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa ngành {major.Name}";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Major major, int[] subjectGroupIds)
        {
            if (!await _context.Faculties.AnyAsync(f => f.Id == major.FacultyId))
                ModelState.AddModelError(nameof(Major.FacultyId), "Vui lòng chọn khoa");

            if (await _context.Majors.AnyAsync(m => m.Code == major.Code && m.Id != major.Id))
                ModelState.AddModelError(nameof(Major.Code), "Mã ngành đã tồn tại");

            if (subjectGroupIds.Length == 0)
                ModelState.AddModelError("SubjectGroups", "Chọn ít nhất một tổ hợp xét tuyển");
        }

        private async Task<List<SelectListItem>> GetFacultyOptionsAsync(int? schoolId)
        {
            var query = _context.Faculties.Include(f => f.School).AsNoTracking();
            if (schoolId.HasValue)
                query = query.Where(f => f.SchoolId == schoolId);

            return await query
                .OrderBy(f => f.School!.Name).ThenBy(f => f.Name)
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = schoolId.HasValue ? f.Name : f.Name + " (" + f.School!.Name + ")"
                })
                .ToListAsync();
        }

        private async Task LoadSchoolAndFacultyAsync(int? schoolId, int? facultyId)
        {
            if (!schoolId.HasValue && facultyId.HasValue)
            {
                schoolId = await _context.Faculties
                    .Where(f => f.Id == facultyId)
                    .Select(f => (int?)f.SchoolId)
                    .FirstOrDefaultAsync();
            }

            ViewBag.SchoolList = new SelectList(
                await _context.Schools.OrderBy(s => s.Name).AsNoTracking().ToListAsync(), "Id", "Name", schoolId);

            var faculties = await GetFacultyOptionsAsync(schoolId);
            foreach (var item in faculties)
                item.Selected = item.Value == facultyId?.ToString();
            ViewBag.FacultyId = faculties;
        }

        private async Task LoadFormDataAsync(int? facultyId, int[] selectedGroupIds)
        {
            await LoadSchoolAndFacultyAsync(null, facultyId);
            ViewBag.SubjectGroups = await _context.SubjectGroups
                .Include(g => g.Subject1)
                .Include(g => g.Subject2)
                .Include(g => g.Subject3)
                .OrderBy(g => g.Code)
                .AsNoTracking()
                .ToListAsync();
            ViewBag.SelectedGroupIds = selectedGroupIds;
        }
    }
}
