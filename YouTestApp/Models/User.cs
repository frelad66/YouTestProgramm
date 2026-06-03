using System.ComponentModel.DataAnnotations;

namespace YouTestApp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Введите корректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "Пароль должен быть не менее 4 символов")]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Display(Name = "Дата регистрации")]
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
