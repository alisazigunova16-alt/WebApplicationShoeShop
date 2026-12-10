using System.Drawing;

namespace shoe_shop.Models
{
    public class OrderItem
    {
        public uint Id { get; set; }
        public uint OrderId { get; set; }
        public uint ProductId { get; set; }
        public ushort SizeId { get; set; }
        public uint Quantity { get; set; }
        public decimal Price { get; set; }

        public virtual Order OrderNavigation { get; set; } = null!;
        public virtual Product ProductNavigation { get; set; } = null!;
        public virtual Size SizeNavigation { get; set; } = null!;
    }
}
