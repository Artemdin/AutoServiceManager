using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class ServiceItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Вкажіть назву послуги.")]
        [StringLength(100, ErrorMessage = "Назва не може перевищувати 100 символів.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть базову вартість.")]
        [Range(0, 1_000_000, ErrorMessage = "Вартість має бути не менше 0.")]
        public decimal Price { get; set; }

        // У яких позиціях замовлень фігурує ця послуга
        public List<OrderService> OrderServices { get; set; } = new();
    }
}