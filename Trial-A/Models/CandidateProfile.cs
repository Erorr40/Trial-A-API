using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Trial_A.Models
{
    public class CandidateProfile
    {
        public int CandidateProfileId { get; set; }
        [Required, Phone]
        public string Phone { get; set; }
        public string? ResumeUrl { get; set; }
        [Required, MaxLength(500)]
        public string Skill { get; set; }
        [Range(0,50)]
        public int YearsOfExperience { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public ApplicationUser User { get; set; }

        public IEnumerable<application> CandidateApplications { get; set; }
    }
}
