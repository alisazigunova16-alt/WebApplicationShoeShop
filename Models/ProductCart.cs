namespace shoe_shop.Models
{
    public class ProductCart
    {
        public uint Id { get; set; }
        public string Category { get; set; } = null!;
        public string Subcategory { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Image { get; set; } = null!;
        public string Production { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Composition { get; set; } = null!;

        public decimal BasePrice { get; set; } 
        public decimal FinalPrice { get; set; } 
        public bool HasDiscount { get; set; } 
        public int TotalQuantity { get; set; } 

        public string QuantityStatus => TotalQuantity > 5 ? "много" : "мало";
    }
}
