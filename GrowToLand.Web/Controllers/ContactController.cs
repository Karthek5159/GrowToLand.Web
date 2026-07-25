using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

