using Microsoft.EntityFrameworkCore;

namespace shoe_shop.Models
{
    public class ShoesContext : DbContext
    {
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Subcategory> Subcategories { get; set; } = null!;
        public DbSet<Manufacturer> Manufacturers { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Size> Sizes { get; set; } = null!;
        public DbSet<StockItem> StockItems { get; set; } = null!;

        public ShoesContext(DbContextOptions<ShoesContext> options) : base(options)
        {
            Database.EnsureCreated(); 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("roles");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("users");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.LastName).HasColumnName("last_name");
                entity.Property(e => e.FirstName).HasColumnName("first_name");
                entity.Property(e => e.MiddleName).HasColumnName("middle_name");
                entity.Property(e => e.Login).HasColumnName("login");
                entity.Property(e => e.RoleId).HasColumnName("role_id");

                entity.HasOne(d => d.RoleNavigation)
                      .WithMany(p => p.Users)
                      .HasForeignKey(d => d.RoleId)
                      .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("orders");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.OrderDate).HasColumnName("order_date");

                entity.HasOne(d => d.UserNavigation)
                      .WithMany(p => p.Orders)
                      .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("order_items");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.OrderId).HasColumnName("order_id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.SizeId).HasColumnName("size_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");
                entity.Property(e => e.Price).HasColumnName("price");

                entity.HasOne(d => d.OrderNavigation)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(d => d.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.ProductNavigation)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(d => d.ProductId);

                entity.HasOne(d => d.SizeNavigation)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(d => d.SizeId);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("categories");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");
            });

            modelBuilder.Entity<Subcategory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("subcategories");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.Name).HasColumnName("name");

                entity.HasOne(d => d.CategoryNavigation)
                      .WithMany(p => p.Subcategories)
                      .HasForeignKey(d => d.CategoryId);
            });

            modelBuilder.Entity<Manufacturer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("manufacturers");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("products");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
                entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.Image).HasColumnName("image");
                entity.Property(e => e.Description).HasColumnName("description");
                entity.Property(e => e.Composition).HasColumnName("composition");
                entity.Property(e => e.Price).HasColumnName("price");

                entity.HasOne(d => d.SubcategoryNavigation)
                      .WithMany(p => p.Products)
                      .HasForeignKey(d => d.SubcategoryId);

                entity.HasOne(d => d.ManufacturerNavigation)
                      .WithMany(p => p.Products)
                      .HasForeignKey(d => d.ManufacturerId);
            });

            modelBuilder.Entity<Size>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("sizes");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Value).HasColumnName("value");
            });

            modelBuilder.Entity<StockItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("stock_items");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.SizeId).HasColumnName("size_id");
                entity.Property(e => e.Quantity).HasColumnName("quantity");

                entity.HasOne(d => d.ProductNavigation)
                      .WithMany(p => p.StockItems)
                      .HasForeignKey(d => d.ProductId);

                entity.HasOne(d => d.SizeNavigation)
                      .WithMany(p => p.StockItems)
                      .HasForeignKey(d => d.SizeId);

                entity.HasIndex(e => new { e.ProductId, e.SizeId }).IsUnique();
            });
        }
    }
}
