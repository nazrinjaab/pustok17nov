using Microsoft.AspNetCore.Mvc;

namespace MVS.Lab.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Blog()
        {
            return View();
        }
        public IActionResult LeftSidebar()
        {
            return View();
        }
    }
}
