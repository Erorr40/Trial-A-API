using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Trial_A.Models;

namespace Trial_A.DTOs.ApplicationDTOs
{
    public class ApplicationDTO
    {
        public int applicationId { get; set; }
        [Required]
        public DateTime applicationDate { get; set; }
        [Required]
        public ApplicationStatus Status { get; set; }
        [MaxLength(2000)]
        public string CoverLetter { get; set; }
        public int CandidateProfileId { get; set; }
        public int JobId { get; set; }
    }
}
