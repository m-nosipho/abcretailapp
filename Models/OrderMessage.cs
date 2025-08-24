namespace abcretailapp.Models
{
    public class OrderMessage
    {
        public string CustomerName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }
}
