using Microsoft.AspNetCore.Mvc;

namespace MVS.Lab.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
