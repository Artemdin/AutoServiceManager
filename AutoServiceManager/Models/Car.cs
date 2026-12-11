using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Car
    {
        public int Id { get; set; }
        public int ClientId { get; set; } // Зовнішній ключ 

        [Required(ErrorMessage = "Вкажіть VIN-код.")]
        [StringLength(17, MinimumLength = 5, ErrorMessage = "VIN-код має містити від 5 до 17 символів.")]
        public string VinCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть держномер.")]
        [StringLength(15, ErrorMessage = "Держномер не може перевищувати 15 символів.")]
        public string PlateNumber { get; set; } = string.Empty; // Держномер 

        [Required(ErrorMessage = "Вкажіть марку авто.")]
        [StringLength(50, ErrorMessage = "Марка не може перевищувати 50 символів.")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть модель авто.")]
        [StringLength(50, ErrorMessage = "Модель не може перевищувати 50 символів.")]
        public string Model { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть рік випуску.")]
        [Range(1900, 2100, ErrorMessage = "Рік випуску має бути від 1900 до 2100.")]
        public int Year { get; set; }

        // Навігація до власника щоб читати car.Client.FullName
        public Client? Client { get; set; }

        // Усі наряд-замовлення по цьому авто
        public List<Order> Orders { get; set; } = new();
    }
}