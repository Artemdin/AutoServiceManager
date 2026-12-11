using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть ПІБ клієнта.")]
        [StringLength(100, ErrorMessage = "ПІБ не може перевищувати 100 символів.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть номер телефону.")]
        [StringLength(20, ErrorMessage = "Телефон не може перевищувати 20 символів.")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]{7,20}$", ErrorMessage = "Введіть коректний номер телефону (наприклад, +380671234567).")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Введіть коректну електронну пошту.")]
        [StringLength(100, ErrorMessage = "Email не може перевищувати 100 символів.")]
        public string? Email { get; set; }

        public List<Car> Cars { get; set; } = new();
    }
}