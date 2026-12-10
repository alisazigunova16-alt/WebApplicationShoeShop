using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Введите логин")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов")]
        public string Login { get; set; } = null!;

        [Required(ErrorMessage = "Введите фамилию")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 100 символов")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Введите имя")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
        public string FirstName { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Отчество слишком длинное")]
        public string? MiddleName { get; set; }
        public byte RoleId { get; set; }
    }
}