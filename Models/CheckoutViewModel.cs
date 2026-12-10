using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Укажите ваш город")]
        [StringLength(100, ErrorMessage = "Название города слишком длинное")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Укажите адрес доставки")]
        [StringLength(255, ErrorMessage = "Адрес слишком длинный")]
        public string Address { get; set; } = null!;

        [Required(ErrorMessage = "Укажите номер телефона")]
        [Phone(ErrorMessage = "Некорректный формат телефона")]
        public string Phone { get; set; } = null!;

        public string? Comment { get; set; }
    }
}
