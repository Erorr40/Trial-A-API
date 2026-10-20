using Trial_A.Models;
using Trial_A.Repository.CustomRepo.AuthRepo;
using Trial_A.Repository.CustomRepo.CompaniesRepo;
using Trial_A.Repository.CustomRepo.JobRepo;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.UnitOfWork
{
    public interface IUnitOfWork
    {
        public IAuthRepo Auth { get; }
        public IJobRepo JobRepo { get; }
        public ICompanyRepo CompanyRepo { get; }
        public IGenaricRepo<application> ApplicationRepo { get; }
        public IGenaricRepo<CandidateProfile> CandidateProfileRepo { get; }

        public Task save();
    }
}
