using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}