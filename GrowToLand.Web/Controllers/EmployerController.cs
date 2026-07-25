using GrowToLand.Web.Data;
using GrowToLand.Web.Models.Entities;
using GrowToLand.Web.Models.Identity;
using GrowToLand.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    [Authorize(Roles = "Employer")]
    public class EmployerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmployerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // ===========================
        // Company Profile
        // ===========================

        [HttpGet]
        public async Task<IActionResult> CompanyProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var company = _context.Companies
                                  .FirstOrDefault(c => c.EmployerId == user.Id);

            if (company == null)
            {
                return View(new CompanyViewModel());
            }

            var model = new CompanyViewModel
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                Tagline = company.Tagline,
                Industry = company.Industry,
                CompanySize = company.CompanySize,
                FoundedYear = company.FoundedYear,
                Website = company.Website,
                Email = company.Email,
                Phone = company.Phone,
                Description = company.Description,
                Country = company.Country,
                State = company.State,
                City = company.City,
                Address = company.Address,
                ZipCode = company.ZipCode,
                LinkedIn = company.LinkedIn,
                Facebook = company.Facebook,
                Instagram = company.Instagram,
                Twitter = company.Twitter,
                ExistingLogo = company.LogoPath
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompanyProfile(CompanyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var company = _context.Companies
                                  .FirstOrDefault(c => c.EmployerId == user.Id);

            if (company == null)
            {
                company = new Company
                {
                    EmployerId = user.Id
                };

                _context.Companies.Add(company);
            }

            company.CompanyName = model.CompanyName;
            company.Tagline = model.Tagline;
            company.Industry = model.Industry;
            company.CompanySize = model.CompanySize;
            company.FoundedYear = model.FoundedYear;
            company.Website = model.Website;
            company.Email = model.Email;
            company.Phone = model.Phone;
            company.Description = model.Description;
            company.Country = model.Country;
            company.State = model.State;
            company.City = model.City;
            company.Address = model.Address;
            company.ZipCode = model.ZipCode;
            company.LinkedIn = model.LinkedIn;
            company.Facebook = model.Facebook;
            company.Instagram = model.Instagram;
            company.Twitter = model.Twitter;

            // Upload Company Logo
            if (model.Logo != null && model.Logo.Length > 0)
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "company");

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(model.Logo.FileName);

                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Logo.CopyToAsync(stream);
                }

                company.LogoPath = "/images/company/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Company Profile Saved Successfully.";

            return RedirectToAction(nameof(CompanyProfile));
        }
        // ===========================
        // Post Job
        // ===========================

        // ===========================
        // Post Job
        // ===========================

        [HttpGet]
        public IActionResult PostJob()
        {
            JobViewModel model = new JobViewModel();

            model.LastDateToApply = DateTime.Today.AddDays(30);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostJob(JobViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var company = _context.Companies
                                  .FirstOrDefault(c => c.EmployerId == user.Id);

            if (company == null)
            {
                TempData["Error"] = "Please complete your Company Profile first.";

                return RedirectToAction(nameof(CompanyProfile));
            }

            Job job = new Job
            {
                JobTitle = model.JobTitle,
                JobCategory = model.JobCategory,
                EmploymentType = model.EmploymentType,
                WorkMode = model.WorkMode,
                ExperienceLevel = model.ExperienceLevel,
                MinimumSalary = model.MinimumSalary,
                SalaryType = model.SalaryType,
                MaximumSalary = model.MaximumSalary,
                Country = model.Country,
                State = model.State,
                City = model.City,
                Skills = model.Skills,
                Description = model.Description,
                Responsibilities = model.Responsibilities,
                Qualifications = model.Qualifications,
                Benefits = model.Benefits,
                Vacancy = model.Vacancy,
                LastDateToApply = model.LastDateToApply,
                IsPublished = model.IsPublished,
                CompanyId = company.Id
            };

            _context.Jobs.Add(job);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Job posted successfully.";

            return RedirectToAction(nameof(ManageJobs));
        }

        // ===========================
        // Manage Jobs
        // ===========================

        [HttpGet]
        public async Task<IActionResult> ManageJobs()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var company = _context.Companies
                                  .FirstOrDefault(c => c.EmployerId == user.Id);

            if (company == null)
                return RedirectToAction(nameof(CompanyProfile));

            var jobs = _context.Jobs
                .Where(j => j.CompanyId == company.Id)
                .OrderByDescending(j => j.CreatedDate)
                .Select(j => new JobListViewModel
                {
                    Id = j.Id,
                    JobTitle = j.JobTitle,
                    JobCategory = j.JobCategory ?? "",
                    EmploymentType = j.EmploymentType ?? "",
                    WorkMode = j.WorkMode ?? "",
                    City = j.City ?? "",
                    State = j.State ?? "",
                    Vacancy = j.Vacancy,
                    CreatedDate = j.CreatedDate,
                    IsPublished = j.IsPublished
                })
                .ToList();

            return View(jobs);
        }

        // ===========================
        // Applicants
        // ===========================

        public IActionResult Applicants()
        {
            return View();
        }

        // ===========================
        // Analytics
        // ===========================

        public IActionResult Analytics()
        {
            return View();
        }

        // ===========================
        // Settings
        // ===========================

        public IActionResult Settings()
        {
            return View();
        }
    }
}