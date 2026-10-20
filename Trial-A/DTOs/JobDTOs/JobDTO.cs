using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Trial_A.Models;

namespace Trial_A.DTOs.JobDTOs
{
    public class JobDTO
    {
        public int JobId { get; set; }
        [Required, MaxLength(150)]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Location { get; set; }
        [Required, Range(0, 1000000)]
        public decimal Salary { get; set; }
        [Required]
        public EmployeType EmploymenyType { get; set; }
        [Required]
        public DateTime PostedDate { get; set; }
        [Required]
        public DateTime Deadline { get; set; }
        [Required]
        public JobStatus Status { get; set; }

        public int CompanyId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }
        [Required, MaxLength(1000)]
        public string CompanyDescription { get; set; }
        public string? Website { get; set; }
        [Required]
        public string CompanyLocation { get; set; }
        public int UserId { get; set; }
    }
}
