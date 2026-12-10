using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class Category
    {
        public ushort Id { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название категории должно быть от 2 до 100 символов")]
        public string Name { get; set; } = null!;

        public virtual ICollection<Subcategory> Subcategories { get; set; } = new List<Subcategory>();
    }
}
