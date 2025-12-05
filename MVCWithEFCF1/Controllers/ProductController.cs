using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Web.Mvc;
using MVCWithEFCF1.Models;
using System.IO;
using System.Net.Http.Headers;

namespace MVCWithEFCF1.Controllers
{
    public class ProductController : Controller
    {

        StoreDbContext dc = new StoreDbContext();

        public ViewResult DisplayProducts()
        {
            dc.Configuration.LazyLoadingEnabled = false;
            var Products = dc.products.Include(P => P.Category).Where(P => P.Discontinued == false);
            return View(Products);
        }
        public ViewResult DisplayProduct(int ProductId)
        {
            dc.Configuration.LazyLoadingEnabled = false;
            Product product = (dc.products.Include(P => P.Category).Where(
      P => P.ProductId == ProductId && P.Discontinued == false)).Single();
            return View(product);
        }
        public ViewResult AddProduct()
        {
            ViewBag.CategoryId = new SelectList(dc.categories, "CategoryId", "CategoryName");
            return View();
        }
        [HttpPost]
        public RedirectToRouteResult AddProduct(Product product, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string DirectoryPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(DirectoryPath))
                {
                    Directory.CreateDirectory(DirectoryPath);
                }
                selectedFile.SaveAs(DirectoryPath + selectedFile.FileName);
                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                product.ProductImage = br.ReadBytes(selectedFile.ContentLength);
                product.ProductImageName = selectedFile.FileName;
            }
            dc.products.Add(product);
            dc.SaveChanges();
            return RedirectToAction("DisplayProducts");
        }

        public ViewResult EditProduct(int ProductId)
        {
            Product product = dc.products.Find(ProductId);
            TempData["ProductImage"] = product.ProductImage;
            TempData["ProductImageName"] = product.ProductImageName;
            ViewBag.CategoryId = new SelectList(dc.categories, "CategoryId", "CategoryName",product.CategoryId);
            return View(product);
        }


        public RedirectToRouteResult UpdateProduct(Product product, HttpPostedFileBase selectedFile)
        {
            if (selectedFile != null)
            {
                string DirectoryPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(DirectoryPath))
                {
                    Directory.CreateDirectory(DirectoryPath);
                }
                selectedFile.SaveAs(DirectoryPath + selectedFile.FileName);
                BinaryReader br = new BinaryReader(selectedFile.InputStream);
                product.ProductImage = br.ReadBytes(selectedFile.ContentLength);
                product.ProductImageName = selectedFile.FileName;
            }
            else if (TempData["ProductImage"] != null && TempData["ProductImageName"] != null)
            {
                product.ProductImage = (byte[])TempData["ProductImage"];
                product.ProductImageName = (string)TempData["ProductImageName"];
            }
            dc.Entry(product).State = EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayProducts");
        }

        public RedirectToRouteResult DeleteProduct(int Id)
        {
            Product product = dc.products.Find(Id);
            product.Discontinued = true;
            dc.Entry(product).State = EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayProducts");
        }
    }
}