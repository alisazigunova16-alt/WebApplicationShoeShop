using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using shoe_shop.Models;
using System.Text.Json;

namespace shoe_shop.Controllers
{
    public class OrderController : Controller
    {
        private readonly ShoesContext _context;

        public OrderController(ShoesContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        [HttpPost]
        public IActionResult AddToCart(uint productId, ushort sizeId, int quantity = 1)
        {
            if (HttpContext.Session.GetString("UserFullName") == null)
                return RedirectToAction("Login", "Account");

            var product = _context.Products.Find(productId);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(c => c.ProductId == productId && c.SizeId == sizeId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    SizeId = sizeId,
                    Quantity = quantity,
                    ProductName = product.Name,
                    Price = product.Price,
                    Image = product.Image
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserFullName") == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            return View(cart);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            if (HttpContext.Session.GetString("UserFullName") == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            if (cart.Count == 0)
                return RedirectToAction("Index", "Catalog");

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            if (HttpContext.Session.GetString("UserFullName") == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            if (cart.Count == 0) return RedirectToAction("Index", "Catalog");

            if (ModelState.IsValid)
            {
                string fullName = HttpContext.Session.GetString("UserFullName")!;
                var user = _context.Users.FirstOrDefault(u => (u.LastName + " " + u.FirstName + " " + (u.MiddleName ?? "")) == fullName);

                if (user == null) return RedirectToAction("Login", "Account");

                var order = new Order
                {
                    UserId = user.Id,
                    OrderDate = DateTime.Now
                };
                _context.Orders.Add(order);
                _context.SaveChanges(); 
                foreach (var item in cart)
                {
                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        SizeId = item.SizeId,
                        Quantity = (uint)item.Quantity,
                        Price = item.Price
                    });
                }
                _context.SaveChanges();

                HttpContext.Session.Remove("Cart");

                return View("OrderSuccess");
            }

            return View(model);
        }

        public IActionResult RemoveFromCart(uint productId, ushort sizeId)
        {
            if (HttpContext.Session.GetString("UserFullName") == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();

            var itemToRemove = cart.FirstOrDefault(c => c.ProductId == productId && c.SizeId == sizeId);

            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }
    }
}
