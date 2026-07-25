using Microsoft.AspNetCore.Mvc;

namespace GrowToLand.Web.Controllers
{
    public class CandidateController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
