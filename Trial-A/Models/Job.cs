using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Trial_A.Models
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EmployeType
    {
        FullTime,
        PartTime,
        Contract,
        Internship
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum JobStatus
    {
        Open,
        Closed
    }
    public class Job
    {
        public int JobId { get; set; }
        [Required, MaxLength(150)]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Location { get; set; }
        [Required, Range(0,1000000)]
        public decimal Salary { get; set; }
        [Required]
        public EmployeType EmploymenyType { get; set; }
        [Required]
        public DateTime PostedDate { get; set; }
        [Required]
        public DateTime Deadline { get; set; }
        [Required]
        public JobStatus Status { get; set; }

        [ForeignKey("Company")]
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public IEnumerable<application> JobApplications { get; set; }
    }
}
