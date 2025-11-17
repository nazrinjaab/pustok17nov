using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVS.Lab.DAL;
using MVS.Lab.Models;
using MVS.Lab.ViewModels;

namespace MVS.Lab.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
       

        public HomeController(AppDbContext context) 
        {
           
            _context = context;
           
        }
        public IActionResult Index()
        {
            List<Slide> slides =_context.Slides.Take(2).ToList();
            List<Book> books = _context.Books.OrderBy(b => b.CreatedAt).Take(4).Include(b => b.BookImages).ToList();
            HomeVM homeVM = new HomeVM
            {
               Books = books,
               Slides = slides

            };
            return View(homeVM);
        }
        public IActionResult Faq()
        {
            return View();
        }
        public IActionResult Contact2()
        {
            return View();
        }
    }
}
