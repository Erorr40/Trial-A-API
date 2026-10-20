using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace Trial_A.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserRole
    {
        Candidate,
        Employer,
        Admin
    }
    [Index(nameof(Email), IsUnique = true)] 
    public class ApplicationUser
    {
        public int ApplicationUserId { get; set; }
        [Required, MaxLength(100), MinLength(3)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public UserRole Role { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }

        public CandidateProfile CandidateProfile { get; set; }
        public IEnumerable<Company> Companies { get; set; }
    }
}
