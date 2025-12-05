using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVCWithEFCF1.Models;
using System.Data.Entity;
namespace MVCWithEFCF1.Controllers
{
    public class CategoryController : Controller
    {
       StoreDbContext dc=new StoreDbContext();

        public ViewResult DisplayCategories()
        {
            var Categories = dc.categories;
            return View(Categories);
        }
       public ViewResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public RedirectToRouteResult AddCategory(Category category)
        {
            dc.categories.Add(category);
            dc.SaveChanges();
            return RedirectToAction("DisplayCategories");
        }
        public ViewResult EditCategory(int CategoryId)
        {
            var Category = dc.categories.Find(CategoryId);
            return View(Category);
        }
        public RedirectToRouteResult UpdateCategory(Category category)
        {
            dc.Entry(category).State=EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayCategories");
        }
        public RedirectToRouteResult DeleteCategory(int  CategoryId)
        {
            dc.Entry(CategoryId).State = EntityState.Deleted;
            dc.SaveChanges();
            return RedirectToAction("DisplayCategories");
        }
       
    }
}