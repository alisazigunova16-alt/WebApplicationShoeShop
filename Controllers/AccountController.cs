using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shoe_shop.Models;

namespace shoe_shop.Controllers
{
    public class AccountController : Controller
    {
        private readonly ShoesContext _context;

        public AccountController(ShoesContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _context.Users
                    .Include(u => u.RoleNavigation) 
                    .FirstOrDefault(u => u.Login == model.Login);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserFullName", $"{user.LastName} {user.FirstName} {user.MiddleName}");
                    HttpContext.Session.SetString("UserRole", user.RoleNavigation?.Name ?? "Пользователь");

                    return RedirectToAction("Index", "Catalog");
                }
                else
                {
                    ModelState.AddModelError("Login", "Пользователь с таким логином не найден. Проверьте правильность ввода.");
                }
            }

            return View(model);
        }

        // 1. Показ формы регистрации (GET)
        [HttpGet]
        public IActionResult Register()
        {
            // Передаем роли для выпадающего списка
            ViewBag.Roles = _context.Roles.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Login == model.Login);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Login", "Пользователь с таким логином уже существует.");
                    ViewBag.Roles = _context.Roles.ToList();
                    return View(model);
                }

                var newUser = new User
                {
                    Login = model.Login,
                    LastName = model.LastName,
                    FirstName = model.FirstName,
                    MiddleName = model.MiddleName,
                    RoleId = 3
                };

                _context.Users.Add(newUser);
                _context.SaveChanges();

                var role = _context.Roles.Find(newUser.RoleId);
                string roleName = role != null ? role.Name : "Пользователь";

                HttpContext.Session.SetString("UserFullName", $"{newUser.LastName} {newUser.FirstName} {newUser.MiddleName}");
                HttpContext.Session.SetString("UserRole", roleName);

                return RedirectToAction("Index", "Catalog");
            }

            ViewBag.Roles = _context.Roles.ToList();
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}