using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Trial_A.DTOs.CandidateProfileDTO
{
    public class CandidateProfileDTO
    {
        [Required, Phone]
        public string Phone { get; set; }
        public string? ResumeUrl { get; set; }
        [Required, MaxLength(500)]
        public string Skill { get; set; }
        [Range(0, 50)]
        public int YearsOfExperience { get; set; }

        public int UserId { get; set; }
    }
}
