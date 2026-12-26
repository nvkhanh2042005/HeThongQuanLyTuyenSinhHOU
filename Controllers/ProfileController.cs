using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var candidate = await _context.Candidates
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidate == null) return RedirectToAction(nameof(Create));
            ViewBag.IsLocked = await IsLockedAsync(candidate.Id);
            return View(candidate);
        }

        public async Task<IActionResult> Create()
        {
            if (User.IsInRole(AppRoles.Staff)) return Forbid();

            var userId = _userManager.GetUserId(User);
            if (await _context.Candidates.AnyAsync(c => c.UserId == userId))
                return RedirectToAction(nameof(Index));

            return View(new Candidate { DateOfBirth = new DateTime(2008, 1, 1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FullName,DateOfBirth,Gender,IdentityNumber,PhoneNumber,Address,Region,PriorityGroup")] Candidate candidate)
        {
            if (User.IsInRole(AppRoles.Staff)) return Forbid();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (await _context.Candidates.AnyAsync(c => c.UserId == user.Id))
                return RedirectToAction(nameof(Index));

            candidate.UserId = user.Id;
            ModelState.Remove(nameof(Candidate.UserId));

            if (await _context.Candidates.AnyAsync(c => c.IdentityNumber == candidate.IdentityNumber))
                ModelState.AddModelError(nameof(Candidate.IdentityNumber), "Số CCCD đã được dùng cho hồ sơ khác");

            if (!ModelState.IsValid) return View(candidate);

            candidate.SubmittedAt = DateTime.Now;
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            if (!await _userManager.IsInRoleAsync(user, AppRoles.Candidate))
                await _userManager.AddToRoleAsync(user, AppRoles.Candidate);
            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "Đã lưu hồ sơ thí sinh";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit()
        {
            var userId = _userManager.GetUserId(User);
            var candidate = await _context.Candidates
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidate == null) return RedirectToAction(nameof(Create));
            if (await IsLockedAsync(candidate.Id))
            {
                TempData["Error"] = "Hồ sơ đã khóa, không thể sửa";
                return RedirectToAction(nameof(Index));
            }
            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [Bind("FullName,DateOfBirth,Gender,IdentityNumber,PhoneNumber,Address,Region,PriorityGroup")] Candidate input)
        {
            var userId = _userManager.GetUserId(User);
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.UserId == userId);
            if (candidate == null) return RedirectToAction(nameof(Create));
            if (await IsLockedAsync(candidate.Id))
            {
                TempData["Error"] = "Hồ sơ đã khóa, không thể sửa";
                return RedirectToAction(nameof(Index));
            }

            ModelState.Remove(nameof(Candidate.UserId));

            if (await _context.Candidates.AnyAsync(c => c.IdentityNumber == input.IdentityNumber && c.Id != candidate.Id))
                ModelState.AddModelError(nameof(Candidate.IdentityNumber), "Số CCCD đã được dùng cho hồ sơ khác");

            if (!ModelState.IsValid) return View(input);

            candidate.FullName = input.FullName;
            candidate.DateOfBirth = input.DateOfBirth;
            candidate.Gender = input.Gender;
            candidate.IdentityNumber = input.IdentityNumber;
            candidate.PhoneNumber = input.PhoneNumber;
            candidate.Address = input.Address;
            candidate.Region = input.Region;
            candidate.PriorityGroup = input.PriorityGroup;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật hồ sơ";
            return RedirectToAction(nameof(Index));
        }

        private Task<bool> IsLockedAsync(int candidateId)
        {
            var today = DateTime.Today;
            return _context.Applications.AnyAsync(a => a.CandidateId == candidateId
                && (a.AdmissionRound!.IsProcessed || a.AdmissionRound.EndDate.Date < today));
        }
    }
}