using Microsoft.AspNetCore.Mvc;

namespace Pronia.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult NotFound()
        {
            return View();
        }

        public IActionResult SingleProduct()
        {
            return View();
        }

    }
}
