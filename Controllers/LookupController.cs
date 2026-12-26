using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;

namespace TuyenSinhOnline.Controllers
{
    [AllowAnonymous]
    public class LookupController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LookupController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? identityNumber)
        {
            identityNumber = identityNumber?.Trim();
            if (string.IsNullOrEmpty(identityNumber) || !Regex.IsMatch(identityNumber, @"^\d{12}$"))
            {
                ViewBag.Error = "Số CCCD phải gồm đúng 12 chữ số";
                return PartialView("_LookupResult", null);
            }

            var candidate = await _context.Candidates
                .Include(c => c.ExamScores).ThenInclude(s => s.Subject)
                .Include(c => c.Applications).ThenInclude(a => a.AdmissionRound)
                .Include(c => c.Applications).ThenInclude(a => a.Major!).ThenInclude(m => m.Faculty!).ThenInclude(f => f.School)
                .Include(c => c.Applications).ThenInclude(a => a.SubjectGroup)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdentityNumber == identityNumber);

            if (candidate == null) ViewBag.Error = "Không tìm thấy thí sinh với số CCCD này";
            return PartialView("_LookupResult", candidate);
        }
    }
}