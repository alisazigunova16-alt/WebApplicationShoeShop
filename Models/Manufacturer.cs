using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class Manufacturer
    {
        public ushort Id { get; set; }

        [Required(ErrorMessage = "Название производителя обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название производителя должно быть от 2 до 100 символов")]
        public string Name { get; set; } = null!;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
