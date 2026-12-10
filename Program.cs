using Microsoft.EntityFrameworkCore;
using shoe_shop.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. –≈√»—“–¿÷»ﬂ —≈–¬»—Œ¬ 
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShoesContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession();

var app = builder.Build();

// 2. Õ¿—“–Œ… ¿  ŒÕ¬≈…≈–¿

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();