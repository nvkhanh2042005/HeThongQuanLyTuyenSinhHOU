using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TuyenSinhOnline.Models;

namespace TuyenSinhOnline.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<School> Schools => Set<School>();
        public DbSet<Faculty> Faculties => Set<Faculty>();
        public DbSet<Major> Majors => Set<Major>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<SubjectGroup> SubjectGroups => Set<SubjectGroup>();
        public DbSet<Candidate> Candidates => Set<Candidate>();
        public DbSet<ExamScore> ExamScores => Set<ExamScore>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<AdmissionRound> AdmissionRounds => Set<AdmissionRound>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<School>().HasIndex(x => x.Code).IsUnique();
            builder.Entity<Faculty>().HasIndex(x => x.Code).IsUnique();
            builder.Entity<Major>().HasIndex(x => x.Code).IsUnique();
            builder.Entity<Subject>().HasIndex(x => x.Code).IsUnique();
            builder.Entity<SubjectGroup>().HasIndex(x => x.Code).IsUnique();
            builder.Entity<Candidate>().HasIndex(x => x.IdentityNumber).IsUnique();
            builder.Entity<Candidate>().HasIndex(x => x.UserId).IsUnique();

            builder.Entity<Faculty>()
                .HasOne(f => f.School).WithMany(s => s.Faculties)
                .HasForeignKey(f => f.SchoolId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Major>()
                .HasOne(m => m.Faculty).WithMany(f => f.Majors)
                .HasForeignKey(m => m.FacultyId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Major>()
                .HasMany(m => m.SubjectGroups).WithMany(g => g.Majors)
                .UsingEntity(j => j.ToTable("MajorSubjectGroups"));

            builder.Entity<SubjectGroup>().HasOne(g => g.Subject1).WithMany()
                .HasForeignKey(g => g.Subject1Id).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<SubjectGroup>().HasOne(g => g.Subject2).WithMany()
                .HasForeignKey(g => g.Subject2Id).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<SubjectGroup>().HasOne(g => g.Subject3).WithMany()
                .HasForeignKey(g => g.Subject3Id).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Candidate>()
                .HasOne(c => c.User).WithMany()
                .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ExamScore>()
                .HasOne(e => e.Candidate).WithMany(c => c.ExamScores)
                .HasForeignKey(e => e.CandidateId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<ExamScore>()
                .HasOne(e => e.Subject).WithMany()
                .HasForeignKey(e => e.SubjectId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ExamScore>()
                .HasIndex(e => new { e.CandidateId, e.SubjectId }).IsUnique();

            builder.Entity<Application>()
                .HasOne(a => a.Candidate).WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId).OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Application>()
                .HasOne(a => a.Major).WithMany(m => m.Applications)
                .HasForeignKey(a => a.MajorId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Application>()
                .HasOne(a => a.SubjectGroup).WithMany()
                .HasForeignKey(a => a.SubjectGroupId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Application>()
                .HasOne(a => a.AdmissionRound).WithMany(r => r.Applications)
                .HasForeignKey(a => a.AdmissionRoundId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Application>()
                .HasIndex(a => new { a.CandidateId, a.AdmissionRoundId, a.Priority }).IsUnique();
            builder.Entity<Application>()
                .HasIndex(a => new { a.CandidateId, a.AdmissionRoundId, a.MajorId }).IsUnique();

            builder.Entity<Subject>().HasData(
                new Subject { Id = 1, Code = "TOAN", Name = "Toán" },
                new Subject { Id = 2, Code = "LY", Name = "Vật lý" },
                new Subject { Id = 3, Code = "HOA", Name = "Hóa học" },
                new Subject { Id = 4, Code = "SINH", Name = "Sinh học" },
                new Subject { Id = 5, Code = "VAN", Name = "Ngữ văn" },
                new Subject { Id = 6, Code = "SU", Name = "Lịch sử" },
                new Subject { Id = 7, Code = "DIA", Name = "Địa lý" },
                new Subject { Id = 8, Code = "ANH", Name = "Tiếng Anh" }
            );

            builder.Entity<SubjectGroup>().HasData(
                new SubjectGroup { Id = 1, Code = "A00", Subject1Id = 1, Subject2Id = 2, Subject3Id = 3 },
                new SubjectGroup { Id = 2, Code = "A01", Subject1Id = 1, Subject2Id = 2, Subject3Id = 8 },
                new SubjectGroup { Id = 3, Code = "B00", Subject1Id = 1, Subject2Id = 3, Subject3Id = 4 },
                new SubjectGroup { Id = 4, Code = "C00", Subject1Id = 5, Subject2Id = 6, Subject3Id = 7 },
                new SubjectGroup { Id = 5, Code = "D01", Subject1Id = 1, Subject2Id = 5, Subject3Id = 8 }
            );
        }
    }
}
