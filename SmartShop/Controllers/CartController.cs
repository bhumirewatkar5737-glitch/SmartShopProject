using Microsoft.AspNetCore.Mvc;
using SmartShop.Models;
using SmartShop.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace SmartShop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");

            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            return View(cart);
        }

        public IActionResult CartItems()
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<List<CartItem>>("cart")
                ?? new List<CartItem>();

            return View("Index", cart);
        }

        public IActionResult AddToCart(int id)
        {
            var products = HomeController.Products;
            var product = products.FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return RedirectToAction("Index", "Home");

            var cart = HttpContext.Session
                .GetObjectFromJson<List<CartItem>>("cart")
                ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == id);

            if (existingItem != null)
                existingItem.Quantity++;
            else
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                });

            HttpContext.Session.SetObjectAsJson("cart", cart);

            return RedirectToAction("Index");
        }
    }
}
