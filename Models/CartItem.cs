namespace shoe_shop.Models
{
    public class CartItem
    {
        public uint ProductId { get; set; }
        public ushort SizeId { get; set; } 
        public int Quantity { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public string? Image { get; set; }
    }
}
