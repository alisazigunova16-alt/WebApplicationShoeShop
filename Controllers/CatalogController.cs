using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoe_shop.Models;

namespace shoe_shop.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ShoesContext _context;

        public CatalogController(ShoesContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string category, string subcategory, string sort, string search)
        {
            var products = await _context.Products
                .Include(p => p.ManufacturerNavigation)
                .Include(p => p.SubcategoryNavigation)
                    .ThenInclude(s => s.CategoryNavigation)
                .Include(p => p.StockItems)
                .ToListAsync();

            var allProducts = products.Select(p =>
            {
                var qty = p.StockItems?.Sum(s => s.Quantity) ?? 0;
                bool hasDiscount = true;

                return new ProductCart
                {
                    Id = p.Id,
                    Category = p.SubcategoryNavigation?.CategoryNavigation?.Name ?? "Без категории",
                    Subcategory = p.SubcategoryNavigation?.Name ?? "Без подкатегории",
                    Name = p.Name,
                    Image = p.Image,
                    Production = p.ManufacturerNavigation?.Name ?? "Неизвестно",
                    Description = p.Description ?? "",
                    Composition = p.Composition ?? "",
                    BasePrice = p.Price,
                    FinalPrice = hasDiscount ? Math.Round(p.Price * 0.75m, 2) : p.Price,
                    HasDiscount = hasDiscount,
                    TotalQuantity = (int)qty
                };
            });

            if (!string.IsNullOrWhiteSpace(category) && category != "Все категории")
            {
                allProducts = allProducts.Where(p => p.Category == category);
            }
            ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "Все категории" : category;

            if (!string.IsNullOrWhiteSpace(subcategory) && subcategory != "Все подкатегории")
            {
                allProducts = allProducts.Where(p => p.Subcategory == subcategory);
            }
            ViewBag.SelectedSubcategory = string.IsNullOrWhiteSpace(subcategory) ? "Все подкатегории" : subcategory;

            switch (sort)
            {
                case "Цена ↑":
                    allProducts = allProducts.OrderBy(p => p.FinalPrice);
                    break;
                case "Цена ↓":
                    allProducts = allProducts.OrderByDescending(p => p.FinalPrice);
                    break;
                default:
                    allProducts = allProducts.OrderBy(p => p.Id);
                    break;
            }
            ViewBag.SelectedSort = string.IsNullOrWhiteSpace(sort) ? "Без сортировки" : sort;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                allProducts = allProducts.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(s)) ||
                    (p.Description != null && p.Description.ToLower().Contains(s)));
            }
            ViewBag.Search = search;

            ViewBag.Categories = await _context.Categories.ToListAsync();
            ViewBag.Subcategories = await _context.Subcategories.ToListAsync();
            ViewBag.SortOptions = new List<string> { "Без сортировки", "Цена ↑", "Цена ↓" };

            return View(allProducts.ToList());
        }

        public async Task<IActionResult> Details(uint id)
        {
            var product = await _context.Products
                .Include(p => p.ManufacturerNavigation)
                .Include(p => p.SubcategoryNavigation)
                .Include(p => p.StockItems)
                    .ThenInclude(s => s.SizeNavigation)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            ViewBag.Sizes = product.StockItems.Where(s => s.Quantity > 0).ToList();

            return View(product);
        }
    }
}
