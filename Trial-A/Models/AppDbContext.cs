using Microsoft.EntityFrameworkCore;

namespace Trial_A.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<application> Applications { get; set; }
        public DbSet<CandidateProfile> CandidateProfiles { get; set; }
        public DbSet<Company> Companys { get; set; }
        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>().HasIndex(e => e.Email).IsUnique(true);
            modelBuilder.Entity<application>().HasIndex(e => new {e.CandidateProfileId, e.JobId}).IsUnique(true);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(e => e.CandidateProfile)
                .WithOne(e => e.User)
                .HasForeignKey<CandidateProfile>(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Company>()
                .HasOne(e => e.User)
                .WithMany(e => e.Companies)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Job>()
                .HasOne(e => e.Company)
                .WithMany(e => e.Jobs)
                .HasForeignKey(e => e.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<application>()
                .HasOne(e => e.CandidateProfile)
                .WithMany(e => e.CandidateApplications)
                .HasForeignKey(e => e.CandidateProfileId)
                .OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<application>()
                .HasOne(e => e.Job)
                .WithMany(e => e.JobApplications)
                .HasForeignKey(e => e.JobId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser { ApplicationUserId = 1, Name = "Ahmed Hassan", Email = "ahmed@ex.com", Password = "123456", Role = UserRole.Candidate, CreatedAt = DateTime.Now.AddDays(-20) },
                new ApplicationUser { ApplicationUserId = 2, Name = "Sara Mohamed", Email = "sara@ex.com", Password = "123456", Role = UserRole.Employer, CreatedAt = DateTime.Now.AddDays(-17) },
                new ApplicationUser { ApplicationUserId = 3, Name = "Omar Ali", Email = "omar@ex.com", Password = "123456", Role = UserRole.Admin, CreatedAt = DateTime.Now.AddDays(-40) }
                );
            modelBuilder.Entity<CandidateProfile>().HasData(
                new CandidateProfile { CandidateProfileId = 1, Phone = "01012345678", ResumeUrl = "example.com/resume1", Skill = "ASP.NET Core", YearsOfExperience = 3, UserId = 1 },
                new CandidateProfile { CandidateProfileId = 2, Phone = "01087654321", ResumeUrl = "example.com/resume2", Skill = "Java", YearsOfExperience = 2, UserId = 2 },
                new CandidateProfile { CandidateProfileId = 3, Phone = "01098765432", ResumeUrl = "example.com/resume3", Skill = "Python", YearsOfExperience = 3, UserId = 3 }
                );
            modelBuilder.Entity<Company>().HasData(
                new Company { CompanyId = 1, Name = "Tech Solutions", Description = "Software development company", Website = "https://techsolutions.example.com", Location = "Cairo", UserId = 1 },
                new Company { CompanyId = 2, Name = "Future Systems", Description = "IT consulting company", Website = "https://futuresystems.example.com", Location = "Giza", UserId = 2 },
                new Company { CompanyId = 3, Name = "Digital Works", Description = "Digital services company", Website = "https://digitalworks.example.com", Location = "Alexandria", UserId = 3 }
                );
            modelBuilder.Entity<Job>().HasData(
                new Job { JobId = 1, Title = "Backend Developer", Description = "Develop Apis using ASP.NET Core", Salary = 30000, Location = "Cairo", EmploymenyType = EmployeType.FullTime, PostedDate = DateTime.Now.AddDays(-15), Status = JobStatus.Open, CompanyId = 1, Deadline = DateTime.Now.AddDays(10) },
                new Job { JobId = 2, Title = "Frontend Developer", Description = "Develop web interfaces", Salary = 25000, Location = "Giza", EmploymenyType = EmployeType.FullTime, PostedDate = DateTime.Now.AddDays(-25), Deadline = DateTime.Now.AddDays(20), Status = JobStatus.Open, CompanyId = 2 },
                new Job { JobId = 3, Title = "Software Tester", Description = "Test software applications", Salary = 20000, Location = "Alexandria", EmploymenyType = EmployeType.Contract, PostedDate = DateTime.Now.AddDays(-10), Deadline = DateTime.Now.AddDays(30), Status = JobStatus.Open, CompanyId = 3 }
                );
            modelBuilder.Entity<application>().HasData(
                new application { applicationId = 1, applicationDate = DateTime.Now.AddDays(-10), Status = ApplicationStatus.Pending, CoverLetter = "Interested in backend development", CandidateProfileId = 1, JobId = 1 },
                new application { applicationId = 2, applicationDate = DateTime.Now.AddDays(-12), Status = ApplicationStatus.UnderReview, CoverLetter = "Experienced in web technologies", CandidateProfileId = 2, JobId = 2 },
                new application { applicationId = 3, applicationDate = DateTime.Now.AddDays(-4), Status = ApplicationStatus.Accepted, CoverLetter = "Interested in software quality", CandidateProfileId = 3, JobId = 3 }
                );
        }
    }
}
