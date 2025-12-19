using Microsoft.AspNetCore.Mvc;

namespace MVSHomeTask2.Controllers
{
    public class BookController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
