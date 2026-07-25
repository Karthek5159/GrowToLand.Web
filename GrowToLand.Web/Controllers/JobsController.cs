using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class JobsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            return View();
        }
    }
}