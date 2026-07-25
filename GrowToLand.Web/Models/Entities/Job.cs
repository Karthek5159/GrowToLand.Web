using System.ComponentModel.DataAnnotations;

namespace GrowToLand.Web.Models.Entities
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        public string JobTitle { get; set; } = string.Empty;

        public string? JobCategory { get; set; }

        public string? EmploymentType { get; set; }

        public string? ExperienceLevel { get; set; }

        public decimal? MinimumSalary { get; set; }

        public decimal? MaximumSalary { get; set; }

        public string? SalaryType { get; set; }

        public string? WorkMode { get; set; }

        public string? Country { get; set; }

        public string? State { get; set; }

        public string? City { get; set; }

        public string? Skills { get; set; }

        public string? Description { get; set; }

        public string? Responsibilities { get; set; }

        public string? Qualifications { get; set; }

        public string? Benefits { get; set; }

        public int Vacancy { get; set; }

        public DateTime LastDateToApply { get; set; }

        public bool IsPublished { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Relationship with Company
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}