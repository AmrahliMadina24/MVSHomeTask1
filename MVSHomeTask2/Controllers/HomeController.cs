using Microsoft.AspNetCore.Mvc;

namespace MVSHomeTask2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
