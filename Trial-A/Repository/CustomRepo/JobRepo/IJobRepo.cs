using Trial_A.DTOs.JobDTOs;
using Trial_A.Models;
using Trial_A.Repository.GenaricRepo;

namespace Trial_A.Repository.CustomRepo.JobRepo
{
    public interface IJobRepo : IGenaricRepo<Job>
    {
        public Task<JobDTO> Thirdhigestsalary();
        public Task<JobDTO> GetByIDWithCompanyData(int JobID);
        public Task<IEnumerable<Job>> Search(string keyword);
    }
}
