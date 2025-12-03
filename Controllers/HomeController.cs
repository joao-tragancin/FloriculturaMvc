using Microsoft.AspNetCore.Mvc;

namespace FloriculturaMvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
