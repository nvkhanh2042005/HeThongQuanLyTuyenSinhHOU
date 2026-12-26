using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Candidate)]
    public class ApplicationsController : Controller
    {
        private const int MaxApplications = 3;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ApplicationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var candidate = await GetCandidateAsync();
            if (candidate == null) return RedirectToAction("Create", "Profile");

            var round = await GetOpenRoundAsync();
            ViewBag.OpenRound = round;
            ViewBag.CanAdd = await GetAddErrorAsync(candidate.Id, round) == null;

            var applications = await _context.Applications
                .Where(a => a.CandidateId == candidate.Id)
                .Include(a => a.AdmissionRound)
                .Include(a => a.Major!).ThenInclude(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(a => a.SubjectGroup)
                .OrderByDescending(a => a.AdmissionRound!.StartDate)
                .ThenBy(a => a.Priority)
                .AsNoTracking()
                .ToListAsync();

            return View(applications);
        }

        public async Task<IActionResult> Create()
        {
            var candidate = await GetCandidateAsync();
            if (candidate == null) return RedirectToAction("Create", "Profile");

            var round = await GetOpenRoundAsync();
            var error = await GetAddErrorAsync(candidate.Id, round);
            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            await LoadFormDataAsync(candidate.Id, round!, null);
            return View(new Application());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int majorId, int subjectGroupId)
        {
            var candidate = await GetCandidateAsync();
            if (candidate == null) return RedirectToAction("Create", "Profile");

            var round = await GetOpenRoundAsync();
            var error = await GetAddErrorAsync(candidate.Id, round);
            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            if (!await _context.Majors.AnyAsync(m => m.Id == majorId))
                ModelState.AddModelError(nameof(Application.MajorId), "Vui lòng chọn ngành");
            else if (!await _context.Majors.AnyAsync(m => m.Id == majorId && m.SubjectGroups.Any(g => g.Id == subjectGroupId)))
                ModelState.AddModelError(nameof(Application.SubjectGroupId), "Vui lòng chọn tổ hợp của ngành đã chọn");

            if (await _context.Applications.AnyAsync(a =>
                    a.CandidateId == candidate.Id && a.AdmissionRoundId == round!.Id && a.MajorId == majorId))
                ModelState.AddModelError(nameof(Application.MajorId), "Bạn đã đăng ký ngành này trong đợt hiện tại");

            if (!ModelState.IsValid)
            {
                await LoadFormDataAsync(candidate.Id, round!, majorId);
                return View(new Application { MajorId = majorId, SubjectGroupId = subjectGroupId });
            }

            var priority = await CountAsync(candidate.Id, round!.Id) + 1;
            _context.Applications.Add(new Application
            {
                CandidateId = candidate.Id,
                AdmissionRoundId = round.Id,
                MajorId = majorId,
                SubjectGroupId = subjectGroupId,
                Priority = priority,
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã đăng ký nguyện vọng {priority}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var candidate = await GetCandidateAsync();
            if (candidate == null) return RedirectToAction("Create", "Profile");

            var application = await _context.Applications
                .Include(a => a.AdmissionRound)
                .FirstOrDefaultAsync(a => a.Id == id && a.CandidateId == candidate.Id);
            if (application == null) return NotFound();

            if (!IsOpen(application.AdmissionRound!))
            {
                TempData["Error"] = "Đợt tuyển sinh đã đóng, không thể xóa nguyện vọng";
                return RedirectToAction(nameof(Index));
            }

            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();

            var remaining = await _context.Applications
                .Where(a => a.CandidateId == candidate.Id && a.AdmissionRoundId == application.AdmissionRoundId)
                .OrderBy(a => a.Priority)
                .ToListAsync();
            for (var i = 0; i < remaining.Count; i++)
            {
                if (remaining[i].Priority == i + 1) continue;
                remaining[i].Priority = i + 1;
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Đã xóa nguyện vọng";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(int id, bool up)
        {
            var candidate = await GetCandidateAsync();
            if (candidate == null) return RedirectToAction("Create", "Profile");

            var application = await _context.Applications
                .Include(a => a.AdmissionRound)
                .Include(a => a.Major)
                .FirstOrDefaultAsync(a => a.Id == id && a.CandidateId == candidate.Id);
            if (application == null) return NotFound();

            if (!IsOpen(application.AdmissionRound!))
            {
                TempData["Error"] = "Đợt tuyển sinh đã đóng, không thể đổi thứ tự nguyện vọng";
                return RedirectToAction(nameof(Index));
            }

            var targetPriority = up ? application.Priority - 1 : application.Priority + 1;
            var other = await _context.Applications.FirstOrDefaultAsync(a =>
                a.CandidateId == candidate.Id &&
                a.AdmissionRoundId == application.AdmissionRoundId &&
                a.Priority == targetPriority);
            if (other == null) return RedirectToAction(nameof(Index));

            await using var transaction = await _context.Database.BeginTransactionAsync();
            var oldPriority = application.Priority;
            application.Priority = 0;
            await _context.SaveChangesAsync();
            other.Priority = oldPriority;
            await _context.SaveChangesAsync();
            application.Priority = targetPriority;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Success"] = $"Đã chuyển nguyện vọng ngành {application.Major!.Code} - {application.Major.Name} từ NV{oldPriority} {(up ? "lên" : "xuống")} NV{targetPriority}";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SubjectGroups(int majorId)
        {
            var groups = await _context.Majors
                .Where(m => m.Id == majorId)
                .SelectMany(m => m.SubjectGroups)
                .OrderBy(g => g.Code)
                .Select(g => new
                {
                    id = g.Id,
                    name = g.Code + " (" + g.Subject1!.Name + ", " + g.Subject2!.Name + ", " + g.Subject3!.Name + ")"
                })
                .ToListAsync();
            return Json(groups);
        }

        private async Task<Candidate?> GetCandidateAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.Candidates.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == userId);
        }

        private async Task<AdmissionRound?> GetOpenRoundAsync()
        {
            var today = DateTime.Today;
            return await _context.AdmissionRounds.AsNoTracking()
                .FirstOrDefaultAsync(r => !r.IsProcessed && r.StartDate.Date <= today && today <= r.EndDate.Date);
        }

        private static bool IsOpen(AdmissionRound round)
        {
            var today = DateTime.Today;
            return !round.IsProcessed && round.StartDate.Date <= today && today <= round.EndDate.Date;
        }

        private Task<int> CountAsync(int candidateId, int roundId) =>
            _context.Applications.CountAsync(a => a.CandidateId == candidateId && a.AdmissionRoundId == roundId);

        private async Task<string?> GetAddErrorAsync(int candidateId, AdmissionRound? round)
        {
            if (round == null) return "Hiện không có đợt tuyển sinh nào đang mở đăng ký";
            if (await _context.Applications.AnyAsync(a => a.CandidateId == candidateId && a.Status == ApplicationStatus.Admitted))
                return "Bạn đã trúng tuyển ở đợt trước nên không thể đăng ký thêm nguyện vọng";
            if (await CountAsync(candidateId, round.Id) >= MaxApplications)
                return $"Bạn đã đăng ký đủ {MaxApplications} nguyện vọng trong {round.Name}";
            return null;
        }

        [HttpGet]
        public async Task<IActionResult> Majors(int schoolId)
        {
            var majors = await GetMajorOptionsAsync(schoolId);
            return Json(majors.Select(m => new { id = m.Value, name = m.Text }));
        }

        private async Task<List<SelectListItem>> GetMajorOptionsAsync(int schoolId)
        {
            return await _context.Majors
                .Where(m => m.Faculty!.SchoolId == schoolId && m.SubjectGroups.Any())
                .OrderBy(m => m.Code)
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.Code + " - " + m.Name + " (" + m.Faculty!.Name + ")"
                })
                .ToListAsync();
        }

        private async Task LoadFormDataAsync(int candidateId, AdmissionRound round, int? majorId)
        {
            var schoolId = await _context.Majors
                .Where(m => m.Id == majorId)
                .Select(m => (int?)m.Faculty!.SchoolId)
                .FirstOrDefaultAsync();

            ViewBag.OpenRound = round;
            ViewBag.NextPriority = await CountAsync(candidateId, round.Id) + 1;
            ViewBag.SchoolId = schoolId;
            ViewBag.SchoolList = new SelectList(
                await _context.Schools
                    .Where(s => s.Faculties.Any(f => f.Majors.Any(m => m.SubjectGroups.Any())))
                    .OrderBy(s => s.Name)
                    .ToListAsync(),
                "Id", "Name", schoolId);
            ViewBag.MajorList = schoolId.HasValue
                ? await GetMajorOptionsAsync(schoolId.Value)
                : new List<SelectListItem>();
        }
    }
}