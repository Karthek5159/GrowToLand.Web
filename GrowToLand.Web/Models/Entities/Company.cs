using System.ComponentModel.DataAnnotations;

namespace GrowToLand.Web.Models.Entities
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        public string? Tagline { get; set; }

        public string? Industry { get; set; }

        public string? CompanySize { get; set; }

        public int? FoundedYear { get; set; }

        public string? Website { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string? Description { get; set; }

        public string? Country { get; set; }

        public string? State { get; set; }

        public string? City { get; set; }

        public string? Address { get; set; }

        public string? ZipCode { get; set; }

        public string? LinkedIn { get; set; }

        public string? Facebook { get; set; }

        public string? Instagram { get; set; }

        public string? Twitter { get; set; }

        public string? LogoPath { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string EmployerId { get; set; } = string.Empty;
    }
}