using System.Diagnostics;
using Kashop1.Data;
using Kashop1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Kashop1.User.Controllers
{
    [Area("User")]
    public class HomeController : Controller
    {
        
        private readonly ILogger<HomeController> _logger;
       ApplicationDbContext context = new ApplicationDbContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //var Cat = _context.Categories.ToList();
            //ViewData["Categories"] = _context.Categories.ToList();
            ViewBag.Categories = context.Categories.ToList();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
