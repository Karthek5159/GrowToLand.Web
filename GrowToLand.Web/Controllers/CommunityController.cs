using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class CommunityController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

