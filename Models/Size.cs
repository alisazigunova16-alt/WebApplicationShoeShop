using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class Size
    {
        public ushort Id { get; set; }

        [Required(ErrorMessage = "Укажите значение размера")]
        [Range(10.0, 60.0, ErrorMessage = "Размер должен быть в диапазоне от 10 до 60")]
        public decimal Value { get; set; }

        public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
