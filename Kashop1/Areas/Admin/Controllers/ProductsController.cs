using Microsoft.AspNetCore.Mvc;
using Kashop1.Models;
using Kashop1.Data;
using System.Runtime.InteropServices;   

namespace Kashop1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public IActionResult Index()
        {
            var products = context.Products.ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = context.Categories.ToList();

            return View(new Product());

        }

        [HttpPost]
        public IActionResult Store(Product request, IFormFile file )
        {
            if (file != null && file.Length >0 )
            {
                var fileName = Guid.NewGuid().ToString();
                fileName += Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\images", fileName);

                using (var stream =System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                request.Image = fileName;

                context.Products.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
             
            return View("Create", request);
        }
    }
}
