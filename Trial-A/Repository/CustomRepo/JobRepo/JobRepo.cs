using Microsoft.EntityFrameworkCore;
using Trial_A.DTOs.JobDTOs;
using Trial_A.Models;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.CustomRepo.JobRepo
{
    public class JobRepo : GenaricRepo<Job>, IJobRepo
    {
        public JobRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<JobDTO> GetByIDWithCompanyData(int JobID)
        {
            var job =await _db.FindAsync(JobID);
            var comp = await _context.Companys.FindAsync(job.CompanyId);
            var jobdto = new JobDTO
            {
                Deadline = job.Deadline,
                Description = job.Description,
                CompanyDescription = comp.Description,
                PostedDate = job.PostedDate,
                CompanyId = job.CompanyId,
                CompanyLocation = comp.Location,
                EmploymenyType = job.EmploymenyType,
                JobId = job.JobId,
                Location = job.Location,
                Name = comp.Name,
                Salary = job.Salary,
                Status = job.Status,
                Title = job.Title,
                UserId = comp.UserId,
                Website = comp.Website
            };
            return jobdto;
        }

        public async Task<IEnumerable<Job>> Search(string keyword)
        {
            return await _db.Where(e => e.Title.Contains(keyword) || e.Description.Contains(keyword)).ToListAsync();
        }

        public async Task<JobDTO> Thirdhigestsalary()
        {
            var jobsSalarys = await _db.OrderBy(e => e.Salary).Select(e => e.Salary).Distinct().ToListAsync();
            var selectedjob = jobsSalarys.Skip(2).Take(1).FirstOrDefault();
            var job = await _db.Where(e => e.Salary == selectedjob).FirstOrDefaultAsync();
            var jobwithcomp =  await GetByIDWithCompanyData(job.JobId);
            return jobwithcomp;
        }
    }
}
