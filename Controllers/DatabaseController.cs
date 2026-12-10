using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoe_shop.Models;

namespace shoe_shop.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly ShoesContext _context;

        public DatabaseController(ShoesContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Roles = _context.Roles.ToList();
            ViewBag.Users = _context.Users.Include(u => u.RoleNavigation).ToList();
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Subcategories = _context.Subcategories.Include(s => s.CategoryNavigation).ToList();
            ViewBag.Manufacturers = _context.Manufacturers.ToList();
            ViewBag.Sizes = _context.Sizes.ToList();

            ViewBag.Products = _context.Products
                .Include(p => p.SubcategoryNavigation)
                .Include(p => p.ManufacturerNavigation)
                .ToList();

            ViewBag.Orders = _context.Orders.Include(o => o.UserNavigation).ToList();

            ViewBag.OrderItems = _context.OrderItems
                .Include(oi => oi.OrderNavigation)
                .Include(oi => oi.ProductNavigation)
                .Include(oi => oi.SizeNavigation)
                .ToList();

            ViewBag.StockItems = _context.StockItems
                .Include(si => si.ProductNavigation)
                .Include(si => si.SizeNavigation)
                .ToList();

            return View();
        }
    }
}
