using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var rounds = _context.AdmissionRounds.AsNoTracking();

            ViewBag.OpenRound = await rounds
                .FirstOrDefaultAsync(r => !r.IsProcessed && r.StartDate.Date <= today && today <= r.EndDate.Date);
            ViewBag.NextRound = await rounds
                .Where(r => r.StartDate.Date > today)
                .OrderBy(r => r.StartDate)
                .FirstOrDefaultAsync();
            ViewBag.SchoolCount = await _context.Schools.CountAsync();

            var majors = await _context.Majors
                .Include(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(m => m.SubjectGroups)
                .AsNoTracking()
                .OrderBy(m => m.Faculty!.School!.Name).ThenBy(m => m.Code)
                .ToListAsync();

            return View(majors);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
