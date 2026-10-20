using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Trial_A.DTOs.CompanyDTOs
{
    public class CompanyDTO
    {
        public int CompanyId { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; }
        [Required, MaxLength(1000)]
        public string Description { get; set; }
        public string? Website { get; set; }
        [Required]
        public string Location { get; set; }

        public int UserId { get; set; }

        public int JobsCounter { get; set; }
    }
}
