using Microsoft.EntityFrameworkCore;
using SmartShop.Models;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add services
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// ✅ Build app
var app = builder.Build();

// ✅ Middleware pipeline (ORDER IS IMPORTANT)
app.UseStaticFiles();

app.UseRouting();

app.UseSession();   // ✅ AFTER UseRouting

app.UseAuthorization();

// ✅ Default route (VERY IMPORTANT for MVC)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();