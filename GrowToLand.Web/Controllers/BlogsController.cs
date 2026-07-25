using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class BlogsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}