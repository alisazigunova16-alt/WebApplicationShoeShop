using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class Order
    {
        public uint Id { get; set; }

        [Required(ErrorMessage = "Необходимо указать пользователя")]
        public uint UserId { get; set; }

        [Required(ErrorMessage = "Дата заказа обязательна")]
        public DateTime OrderDate { get; set; }

        public virtual User UserNavigation { get; set; } = null!;
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
