using Microsoft.AspNetCore.Mvc;
using SmartShop.Models;
using System.Linq;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Orders()
    {
        var data = _context.Orders.ToList();
        return View(data);
    }
}
