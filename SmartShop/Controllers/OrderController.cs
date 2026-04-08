using Microsoft.AspNetCore.Mvc;
using SmartShop.Models;
using SmartShop.Helpers;
using System;
using System.Collections.Generic;

namespace SmartShop.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Checkout(string name, string email, string address)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            Order order = new Order()
            {
                CustomerName = name,
                CustomerEmail = email,
                Address = address,
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                OrderItem oi = new OrderItem()
                {
                    ProductId = item.ProductId,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    OrderId = order.Id
                };

                _context.OrderItems.Add(oi);
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("cart");

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
