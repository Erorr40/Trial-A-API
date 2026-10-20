using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trial_A.DTOs.AuthDTOs;
using Trial_A.Models;
using Trial_A.Repository.CustomRepo.AuthRepo;
using Trial_A.Repository.UnitOfWork;

namespace Trial_A.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        readonly IUnitOfWork Repo;

        public AuthController(IUnitOfWork repo)
        {
            Repo = repo;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> login (LoginDTO loginDTO)
        {
            if (loginDTO == null) return BadRequest("Put Email and Password");
            var token = await Repo.Auth.Login(loginDTO);
            if (token == null) return Unauthorized("Invalid Email or Password");
            return Ok(token);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> register(RegisterDTO registerDTO)
        {
            if (registerDTO == null) return BadRequest();
            if (registerDTO.Role == UserRole.Admin) return BadRequest("You Can't Register With Admin Perms");
            var register = new ApplicationUser
            {
                CreatedAt = DateTime.UtcNow,
                Email = registerDTO.Email,
                Name = registerDTO.Name,
                Password = registerDTO.Password,
                Role = registerDTO.Role
            };
            var registerRequest =await Repo.Auth.Register(register);
            if (registerRequest == false) return BadRequest("Email Already Found !");
            return Ok(registerDTO);
        }
    }
}
