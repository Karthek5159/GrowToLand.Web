using System.ComponentModel.DataAnnotations;

namespace GrowToLand.Web.ViewModels
{
    public class JobViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Job Title")]
        public string JobTitle { get; set; } = string.Empty;

        [Required]
        public string JobCategory { get; set; } = string.Empty;

        [Required]
        public string EmploymentType { get; set; } = string.Empty;

        [Required]
        public string WorkMode { get; set; } = string.Empty;

        public string? ExperienceLevel { get; set; }

        public decimal? MinimumSalary { get; set; }

        public decimal? MaximumSalary { get; set; }

        public string? Country { get; set; }

        public string? State { get; set; }

        public string? City { get; set; }

        [Display(Name = "Required Skills")]
        public string? Skills { get; set; }

        [Display(Name = "Job Description")]
        public string? Description { get; set; }

        public string? Responsibilities { get; set; }

        public string? Qualifications { get; set; }

        public string? Benefits { get; set; }

        [Display(Name = "Number of Vacancies")]
        public int Vacancy { get; set; } = 1;

        [Display(Name = "Last Date To Apply")]
        [DataType(DataType.Date)]
        public DateTime LastDateToApply { get; set; }

        public bool IsPublished { get; set; }

     

        public string SalaryType { get; set; } = "Annual";
    }
}