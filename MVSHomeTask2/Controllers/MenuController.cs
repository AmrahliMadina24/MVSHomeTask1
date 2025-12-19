using Microsoft.AspNetCore.Mvc;

namespace MVSHomeTask2.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
