using Humanizer.Localisation.DateToOrdinalWords;
using Kashop1.Data;
using Kashop1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;
using Microsoft.Identity.Client;

namespace Kashop1.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        public IActionResult Index()
        {
            var cat = context.Categories.ToList();
            return View(cat);
        }
        public IActionResult Create()
        {
            
            return View(new Category());
        }

        public IActionResult Store(Category requset)
        {
           if (!ModelState.IsValid)
            {
                return View("Create",requset);
            }
            context.Categories.Add(requset);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id) {

            var cat = context.Categories.Find(id);

            return View(cat);
        }
        public IActionResult Update(Category request)
        {
            if (!ModelState.IsValid)
            {
                return View("edit", request);
            }

            var cat = context.Categories.Find(request.Id);
            cat.Name = request.Name;



            //context.Categories.Update(request);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var cat = context.Categories.Find(id);
            context.Categories.Remove(cat);
            context.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
