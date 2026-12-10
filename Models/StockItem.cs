namespace shoe_shop.Models
{
    public class StockItem
    {
        public uint Id { get; set; }
        public uint ProductId { get; set; }
        public ushort SizeId { get; set; }
        public uint Quantity { get; set; }

        public virtual Product ProductNavigation { get; set; } = null!;
        public virtual Size SizeNavigation { get; set; } = null!;
    }
}
