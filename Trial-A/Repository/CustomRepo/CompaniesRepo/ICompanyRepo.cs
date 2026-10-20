using Trial_A.DTOs.CompanyDTOs;
using Trial_A.Models;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.CustomRepo.CompaniesRepo
{
    public interface ICompanyRepo : IGenaricRepo<Company>
    {
        public Task<CompanyDTO> mostJobs();
    }
}
