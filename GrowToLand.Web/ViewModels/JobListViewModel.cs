namespace GrowToLand.Web.ViewModels
{
    public class JobListViewModel
    {
        public int Id { get; set; }

        public string JobTitle { get; set; } = string.Empty;

        public string JobCategory { get; set; } = string.Empty;

        public string EmploymentType { get; set; } = string.Empty;

        public string WorkMode { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public bool IsPublished { get; set; }

        public int Vacancy { get; set; }
    }
}