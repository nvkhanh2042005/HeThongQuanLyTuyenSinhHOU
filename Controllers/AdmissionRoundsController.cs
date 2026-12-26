using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;
using TuyenSinhOnline.Services;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class AdmissionRoundsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AdmissionService _admissionService;
        private readonly StatisticsService _statisticsService;

        public AdmissionRoundsController(ApplicationDbContext context, AdmissionService admissionService,
            StatisticsService statisticsService)
        {
            _context = context;
            _admissionService = admissionService;
            _statisticsService = statisticsService;
        }

        public async Task<IActionResult> Index()
        {
            var rounds = await _context.AdmissionRounds
                .OrderByDescending(r => r.StartDate)
                .AsNoTracking()
                .ToListAsync();
            return View(rounds);
        }

        public IActionResult Create()
        {
            var today = DateTime.Today;
            return View(new AdmissionRound { StartDate = today, EndDate = today.AddDays(30) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,StartDate,EndDate")] AdmissionRound round)
        {
            await ValidateAsync(round);
            if (!ModelState.IsValid) return View(round);

            _context.AdmissionRounds.Add(round);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo đợt {round.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var round = await _context.AdmissionRounds.FindAsync(id);
            if (round == null) return NotFound();
            if (round.IsProcessed)
            {
                TempData["Error"] = "Đợt đã xét tuyển, không thể sửa";
                return RedirectToAction(nameof(Index));
            }
            return View(round);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,StartDate,EndDate")] AdmissionRound input)
        {
            if (id != input.Id) return NotFound();

            var round = await _context.AdmissionRounds.FindAsync(id);
            if (round == null) return NotFound();
            if (round.IsProcessed)
            {
                TempData["Error"] = "Đợt đã xét tuyển, không thể sửa";
                return RedirectToAction(nameof(Index));
            }

            await ValidateAsync(input);
            if (!ModelState.IsValid) return View(input);

            round.Name = input.Name;
            round.StartDate = input.StartDate;
            round.EndDate = input.EndDate;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật đợt {round.Name}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var round = await _context.AdmissionRounds.FindAsync(id);
            if (round == null) return NotFound();

            if (round.IsProcessed)
            {
                TempData["Error"] = "Đợt đã xét tuyển, không thể xóa";
                return RedirectToAction(nameof(Index));
            }

            if (await _context.Applications.AnyAsync(a => a.AdmissionRoundId == id))
            {
                TempData["Error"] = "Đợt đã có nguyện vọng đăng ký, không thể xóa";
                return RedirectToAction(nameof(Index));
            }

            _context.AdmissionRounds.Remove(round);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa đợt {round.Name}";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Results(int id)
        {
            var round = await _context.AdmissionRounds.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (round == null) return NotFound();
            if (!round.IsProcessed)
            {
                TempData["Error"] = "Đợt chưa xét tuyển nên chưa có kết quả";
                return RedirectToAction(nameof(Index));
            }

            var applications = await _context.Applications
                .Where(a => a.AdmissionRoundId == id)
                .Include(a => a.Candidate)
                .Include(a => a.Major!).ThenInclude(m => m.Faculty!).ThenInclude(f => f.School)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Round = round;
            return View(applications);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(int id)
        {
            try
            {
                var (total, admitted) = await _admissionService.ProcessRoundAsync(id);
                _statisticsService.Invalidate(id);
                TempData["Success"] = $"Đã xét tuyển {total} nguyện vọng, có {admitted} thí sinh trúng tuyển";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(AdmissionRound round)
        {
            if (round.EndDate.Date < round.StartDate.Date)
                ModelState.AddModelError(nameof(AdmissionRound.EndDate), "Ngày kết thúc phải sau ngày bắt đầu");

            var overlapped = await _context.AdmissionRounds.AnyAsync(r =>
                r.Id != round.Id &&
                r.StartDate.Date <= round.EndDate.Date &&
                round.StartDate.Date <= r.EndDate.Date);
            if (overlapped)
                ModelState.AddModelError(string.Empty, "Thời gian trùng với một đợt tuyển sinh khác");
        }
    }
}