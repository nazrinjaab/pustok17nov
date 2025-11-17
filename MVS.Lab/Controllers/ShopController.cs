using Microsoft.AspNetCore.Mvc;

namespace MVS.Lab.Controllers
{
    public class ShopController : Controller
    {

        public IActionResult Wishlist()
        {
            return View();
        }
    }
}
