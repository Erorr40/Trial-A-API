using Microsoft.EntityFrameworkCore;
using Trial_A.DTOs.CompanyDTOs;
using Trial_A.Models;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.CustomRepo.CompaniesRepo
{
    public class CompanyRepo : GenaricRepo<Company>, ICompanyRepo
    {
        public CompanyRepo(AppDbContext context) : base(context)
        {
        }

        public async Task<CompanyDTO> mostJobs()
        {
            var obj = await _db.Include(e => e.Jobs).ToListAsync();
            var top = 0;
            foreach (var item in obj)
            {
                var t = item.Jobs.Count();
                if (int.Parse(t.ToString()) > top) top = item.Jobs.Count();
            }
            return await _db.Where(e => e.Jobs.Count() == top).Select(e => new CompanyDTO
            {
                Name = e.Name,
                Description = e.Description,
                CompanyId = e.CompanyId,
                JobsCounter = top,
                Location = e.Location,
                UserId = e.UserId,
                Website = e.Website
            }).FirstOrDefaultAsync();
        }
    }
}
