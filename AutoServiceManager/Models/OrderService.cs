namespace AutoServiceManager.Models
{
    public class OrderService
    {
        public int OrderId { get; set; } 
        public int ServiceId { get; set; } 

        public int Quantity { get; set; } 
        public decimal ActualPrice { get; set; } 

        public Order? Order { get; set; }
        public ServiceItem? Service { get; set; }
    }
}