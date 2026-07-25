using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using static System.Collections.Specialized.BitVector32;

namespace GrowToLand.Web.ViewModels
{
    public class CompanyViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Company Name is required")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; } = string.Empty;

        [Display(Name = "Company Tagline")]
        public string? Tagline { get; set; }

        [Display(Name = "Industry")]
        public string? Industry { get; set; }

        [Display(Name = "Company Size")]
        public string? CompanySize { get; set; }

        [Display(Name = "Founded Year")]
        public int? FoundedYear { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [Url]
        public string? Website { get; set; }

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

        public IFormFile? Logo { get; set; }

        public string? ExistingLogo { get; set; }
    }


}
