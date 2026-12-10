namespace shoe_shop.Models
{
    public class Subcategory
    {
        public ushort Id { get; set; }
        public ushort CategoryId { get; set; }
        public string Name { get; set; } = null!;

        public virtual Category CategoryNavigation { get; set; } = null!;
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
