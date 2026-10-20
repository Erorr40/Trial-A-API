using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Trial_A.DTOs.AuthDTOs;
using Trial_A.Models;

namespace Trial_A.Repository.CustomRepo.AuthRepo
{
    public class AuthRepo : IAuthRepo
    {
        readonly AppDbContext _context;
        readonly IConfiguration _configuration;

        public AuthRepo(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        string GenerateToken(ApplicationUser user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.ApplicationUserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddHours(int.Parse(_configuration["JWT:ExpiresInHours"]!))
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<LoginCompletedDTO> Login(LoginDTO loginDTO)
        {
            if (loginDTO == null) return null;
            var user = await _context.Users.FirstOrDefaultAsync(e => e.Email == loginDTO.Email);
            if (user == null) return null;
            if (user.Password == loginDTO.Password)
            {
                var token = GenerateToken(user);
                return new LoginCompletedDTO
                {
                    Token = token,
                    ApplicationUserId = user.ApplicationUserId,
                    Role = user.Role
                };
            }
            return null;
        }

        public async Task<bool> Register(ApplicationUser user)
        {
            if (user == null) return false;
            var reg = await _context.Users.FirstOrDefaultAsync(e => e.Email == user.Email);
            if (reg != null) return false;
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
