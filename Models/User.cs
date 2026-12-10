using System.ComponentModel.DataAnnotations;

namespace shoe_shop.Models
{
    public class User
    {
            public uint Id { get; set; }

            [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Фамилия должна быть от 2 до 100 символов")]
            public string LastName { get; set; } = null!;

            [Required(ErrorMessage = "Имя обязательно для заполнения")]
            [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно быть от 2 до 100 символов")]
            public string FirstName { get; set; } = null!;

            [StringLength(100, ErrorMessage = "Отчество не должно превышать 100 символов")]
            public string? MiddleName { get; set; }

            [Required(ErrorMessage = "Логин обязателен")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 50 символов")]
            public string Login { get; set; } = null!;

            public byte RoleId { get; set; }
            public virtual Role RoleNavigation { get; set; } = null!;
            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
