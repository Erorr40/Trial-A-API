using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Trial_A.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ApplicationStatus
    {
        Pending,
        UnderReview,
        Accepted,
        Rejected
    }
    public class application
    {
        public int applicationId { get; set; }
        [Required]
        public DateTime applicationDate { get; set; }
        [Required]
        public ApplicationStatus Status { get; set; }
        [MaxLength(2000)]
        public string? CoverLetter { get; set; }
        
        public int CandidateProfileId { get; set; }
        public CandidateProfile CandidateProfile { get; set; }

        [ForeignKey("Job")]
        public int JobId { get; set; }
        public Job Job { get; set; }
    }
}
