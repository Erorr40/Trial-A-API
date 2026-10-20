using Trial_A.Models;
using Trial_A.Repository.CustomRepo.AuthRepo;
using Trial_A.Repository.CustomRepo.CompaniesRepo;
using Trial_A.Repository.CustomRepo.JobRepo;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context, IAuthRepo auth, IJobRepo jobRepo, ICompanyRepo companyRepo, IGenaricRepo<application> applicationRepo, IGenaricRepo<CandidateProfile> candidateProfileRepo)
        {
            _context = context;
            Auth = auth;
            JobRepo = jobRepo;
            CompanyRepo = companyRepo;
            ApplicationRepo = applicationRepo;
            CandidateProfileRepo = candidateProfileRepo;
        }

        public IAuthRepo Auth { get; }
        public IJobRepo JobRepo { get; }
        public ICompanyRepo CompanyRepo { get; }
        public IGenaricRepo<application> ApplicationRepo { get; }
        public IGenaricRepo<CandidateProfile> CandidateProfileRepo { get; }



        public async Task save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
