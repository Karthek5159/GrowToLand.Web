using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class CompaniesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

