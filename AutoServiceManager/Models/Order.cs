using System.ComponentModel.DataAnnotations;

namespace AutoServiceManager.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Оберіть автомобіль.")]
        [Range(1, int.MaxValue, ErrorMessage = "Оберіть автомобіль.")]
        public int CarId { get; set; } // Зовнішній ключ на cars.id

        public int? MechanicId { get; set; }

        [Required(ErrorMessage = "Вкажіть пробіг.")]
        [Range(0, 2_000_000, ErrorMessage = "Пробіг має бути від 0 до 2 000 000 км.")]
        public int Mileage { get; set; }

        [Required(ErrorMessage = "Оберіть статус.")]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public Car? Car { get; set; }
        public Mechanic? Mechanic { get; set; }

        // Рядки виконаних послуг у межах цього замовлення
        public List<OrderService> OrderServices { get; set; } = new();
    }
}