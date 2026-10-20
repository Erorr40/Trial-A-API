using Trial_A.DTOs.AuthDTOs;
using Trial_A.Models;

namespace Trial_A.Repository.CustomRepo.AuthRepo
{
    public interface IAuthRepo
    {
        public Task<LoginCompletedDTO> Login(LoginDTO loginDTO);
        public Task<bool> Register(ApplicationUser user);
    }
}
