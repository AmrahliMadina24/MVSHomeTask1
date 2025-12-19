using Microsoft.AspNetCore.Mvc;

namespace MVSHomeTask2.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
