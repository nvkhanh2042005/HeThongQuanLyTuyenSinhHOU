using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Services;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class StatisticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly StatisticsService _statisticsService;

        public StatisticsController(ApplicationDbContext context, StatisticsService statisticsService)
        {
            _context = context;
            _statisticsService = statisticsService;
        }

        public async Task<IActionResult> Index(int? roundId)
        {
            var rounds = await _context.AdmissionRounds.AsNoTracking()
                .OrderByDescending(r => r.StartDate)
                .ToListAsync();

            var selectedId = roundId
                ?? rounds.FirstOrDefault(r => r.IsProcessed)?.Id
                ?? rounds.FirstOrDefault()?.Id;

            ViewBag.RoundList = new SelectList(rounds, "Id", "Name", selectedId);
            if (selectedId == null) return View(null);

            var report = await _statisticsService.GetReportAsync(selectedId.Value);
            if (report == null) return NotFound();
            return View(report);
        }
    }
}