namespace AutoServiceManager.Models
{
    public class Mechanic
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty; 
        public string? Specialization { get; set; }
        public string Phone { get; set; } = string.Empty; 

        // Замовлення, закріплені за механіком
        public List<Order> Orders { get; set; } = new();
    }
}