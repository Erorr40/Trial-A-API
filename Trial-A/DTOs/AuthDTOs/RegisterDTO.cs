using System.ComponentModel.DataAnnotations;
using Trial_A.Models;

namespace Trial_A.DTOs.AuthDTOs
{
    public class RegisterDTO
    {
        [Required, MaxLength(100), MinLength(3)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public UserRole Role { get; set; }
    }
}
