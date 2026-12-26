using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Data
{
    public static class DemoData
    {
        public const string CandidatePassword = "ThiSinh@123";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            if (await context.Schools.AnyAsync()) return;

            var a00 = await context.SubjectGroups.FirstAsync(g => g.Code == "A00");

            var school = new School { Code = "DHTT", Name = "Trường Đại học Trực tuyến", Address = "Hà Nội" };
            var itFaculty = new Faculty { Code = "CNTT", Name = "Khoa Công nghệ thông tin", School = school };
            var bizFaculty = new Faculty { Code = "KT", Name = "Khoa Kinh tế", School = school };

            var cntt = new Major { Code = "7480201", Name = "Công nghệ thông tin", Faculty = itFaculty, Quota = 2, MinScore = 20 };
            var qtkd = new Major { Code = "7340101", Name = "Quản trị kinh doanh", Faculty = bizFaculty, Quota = 2, MinScore = 18 };
            cntt.SubjectGroups.Add(a00);
            qtkd.SubjectGroups.Add(a00);
            context.Majors.AddRange(cntt, qtkd);

            var today = DateTime.Today;
            var round1 = new AdmissionRound { Name = "Đợt 1", StartDate = today.AddDays(-30), EndDate = today.AddDays(-1) };
            var round2 = new AdmissionRound { Name = "Đợt 2", StartDate = today, EndDate = today.AddDays(30) };
            context.AdmissionRounds.AddRange(round1, round2);

            var samples = new[]
            {
                (Name: "Nguyễn Văn An", Region: Region.KV3, Scores: new decimal[] { 9, 9, 9 }, Majors: new[] { cntt, qtkd }),
                (Name: "Trần Thị Bình", Region: Region.KV3, Scores: new decimal[] { 8, 8, 8 }, Majors: new[] { cntt, qtkd }),
                (Name: "Lê Văn Cường", Region: Region.KV3, Scores: new decimal[] { 7, 7, 8 }, Majors: new[] { cntt, qtkd }),
                (Name: "Phạm Thị Dung", Region: Region.KV3, Scores: new decimal[] { 7, 7, 7 }, Majors: new[] { qtkd }),
                (Name: "Hoàng Văn Em", Region: Region.KV1, Scores: new decimal[] { 6, 6, 6 }, Majors: new[] { qtkd }),
                (Name: "Vũ Thị Giang", Region: Region.KV3, Scores: new decimal[] { 5, 5, 6 }, Majors: new[] { qtkd }),
                (Name: "Bùi Thị Hoa", Region: Region.KV3, Scores: new decimal[0], Majors: new[] { cntt })
            };

            for (var i = 0; i < samples.Length; i++)
            {
                var sample = samples[i];
                var email = $"thisinh{i + 1:D2}@demo.vn";
                var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userManager.CreateAsync(user, CandidatePassword);
                await userManager.AddToRoleAsync(user, AppRoles.Candidate);

                var candidate = new Candidate
                {
                    UserId = user.Id,
                    FullName = sample.Name,
                    DateOfBirth = new DateTime(2008, 1, i + 1),
                    Gender = i % 2 == 0 ? "Nam" : "Nữ",
                    IdentityNumber = $"00120800{i + 1:D4}",
                    Region = sample.Region
                };

                for (var s = 0; s < sample.Scores.Length; s++)
                {
                    candidate.ExamScores.Add(new ExamScore { SubjectId = s + 1, Score = sample.Scores[s] });
                }

                for (var p = 0; p < sample.Majors.Length; p++)
                {
                    candidate.Applications.Add(new Application
                    {
                        AdmissionRound = round1,
                        Major = sample.Majors[p],
                        SubjectGroup = a00,
                        Priority = p + 1,
                        AppliedAt = round1.StartDate.AddDays(1).AddHours(i)
                    });
                }

                context.Candidates.Add(candidate);
            }

            await context.SaveChangesAsync();
        }
    }
}