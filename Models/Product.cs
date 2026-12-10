using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class Product
    {
        public uint Id { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать подкатегорию")]
        public ushort SubcategoryId { get; set; }

        [Required(ErrorMessage = "Необходимо выбрать производителя")]
        public ushort ManufacturerId { get; set; }

        [Required(ErrorMessage = "Название товара обязательно")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 255 символов")]
        public string Name { get; set; } = null!;

        [StringLength(255, ErrorMessage = "Имя файла изображения слишком длинное")]
        public string? Image { get; set; }

        public string? Description { get; set; }
        public string? Composition { get; set; }

        [Required(ErrorMessage = "Укажите цену товара")]
        [Range(1, 1000000, ErrorMessage = "Цена должна быть в диапазоне от 1 до 1 000 000 рублей")]
        public decimal Price { get; set; }

        public virtual Subcategory SubcategoryNavigation { get; set; } = null!;
        public virtual Manufacturer ManufacturerNavigation { get; set; } = null!;
        public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}

