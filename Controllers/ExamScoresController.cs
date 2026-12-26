using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Data;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Controllers
{
    [Authorize(Roles = AppRoles.Staff)]
    public class ExamScoresController : Controller
    {
        private const int MaxResults = 20;
        private readonly ApplicationDbContext _context;

        public ExamScoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? keyword)
        {
            var query = _context.Candidates.AsNoTracking().Include(c => c.ExamScores).AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(c => c.FullName.Contains(keyword) || c.IdentityNumber.Contains(keyword));
            }

            var candidates = await query
                .OrderBy(c => c.FullName)
                .Take(MaxResults)
                .ToListAsync();

            return PartialView("_CandidateList", candidates);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int candidateId)
        {
            var model = await BuildModelAsync(candidateId);
            if (model == null) return NotFound();
            return PartialView("_ScoreForm", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ScoreEntryViewModel input)
        {
            var model = await BuildModelAsync(input.CandidateId);
            if (model == null) return NotFound();

            foreach (var item in model.Items)
            {
                item.Score = input.Items.FirstOrDefault(i => i.SubjectId == item.SubjectId)?.Score;
            }

            if (!ModelState.IsValid)
            {
                return PartialView("_ScoreForm", model);
            }

            var existing = await _context.ExamScores
                .Where(s => s.CandidateId == model.CandidateId)
                .ToListAsync();

            foreach (var item in model.Items)
            {
                var score = existing.FirstOrDefault(s => s.SubjectId == item.SubjectId);
                if (item.Score == null)
                {
                    if (score != null) _context.ExamScores.Remove(score);
                }
                else if (score == null)
                {
                    _context.ExamScores.Add(new ExamScore
                    {
                        CandidateId = model.CandidateId,
                        SubjectId = item.SubjectId,
                        Score = item.Score.Value
                    });
                }
                else
                {
                    score.Score = item.Score.Value;
                }
            }

            await _context.SaveChangesAsync();
            ViewBag.Success = $"Đã lưu điểm cho thí sinh {model.FullName}";
            return PartialView("_ScoreForm", model);
        }

        private async Task<ScoreEntryViewModel?> BuildModelAsync(int candidateId)
        {
            var candidate = await _context.Candidates.AsNoTracking()
                .Include(c => c.ExamScores)
                .FirstOrDefaultAsync(c => c.Id == candidateId);
            if (candidate == null) return null;

            var subjects = await _context.Subjects.AsNoTracking()
                .OrderBy(s => s.Id)
                .ToListAsync();

            return new ScoreEntryViewModel
            {
                CandidateId = candidate.Id,
                FullName = candidate.FullName,
                IdentityNumber = candidate.IdentityNumber,
                Items = subjects.Select(s => new ScoreItem
                {
                    SubjectId = s.Id,
                    SubjectName = s.Name,
                    Score = candidate.ExamScores.FirstOrDefault(e => e.SubjectId == s.Id)?.Score
                }).ToList()
            };
        }
    }
}