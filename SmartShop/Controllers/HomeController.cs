
using Microsoft.AspNetCore.Mvc;
using SmartShop.Models;
using System.Collections.Generic;

namespace SmartShop.Controllers
{
    public class HomeController : Controller
    {
        public static List<Product> Products = new List<Product>()
{
    new Product { ProductId = 1, Name = "Face Wash", Price = 200, ImageUrl = "/images/products/facewash.jpg" },

    new Product { ProductId = 2, Name = "Shampoo", Price = 299, ImageUrl = "/images/products/shampoo.jpg" },

    new Product { ProductId = 3, Name = "Hair Oil", Price = 399, ImageUrl = "/images/products/hairoil.jpg" },

    new Product { ProductId = 4, Name = "Body Lotion", Price = 250, ImageUrl = "/images/products/lotion.jpg" }
};

        public IActionResult Index()
        {

            ViewBag.Count = Products.Count;
            return View(Products);
        }
    }
}
