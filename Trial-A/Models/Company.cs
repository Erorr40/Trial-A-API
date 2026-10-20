using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Trial_A.Models
{
    public class Company
    {
        public int CompanyId { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; }
        [Required, MaxLength(1000)]
        public string Description { get; set; }
        public string? Website { get; set; }
        [Required]
        public string Location { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public ApplicationUser User { get; set; }
        public IEnumerable<Job> Jobs { get; set; }
    }
}
