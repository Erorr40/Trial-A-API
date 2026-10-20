using Trial_A.Models;

namespace Trial_A.DTOs.AuthDTOs
{
    public class LoginCompletedDTO
    {
        public int ApplicationUserId { get; set; }
        public UserRole Role { get; set; } 
        public string Token { get; set; }
    }
}
