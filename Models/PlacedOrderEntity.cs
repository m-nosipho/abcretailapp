using Azure;
using Azure.Data.Tables;

namespace abcretailapp.Models
{
    public class PlacedOrderEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Retail";
        public string RowKey { get; set; } = Guid.NewGuid().ToString("N"); // order id
        public string CustomerName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public double UnitCost { get; set; }
        public double TotalCost { get; set; }
        public DateTime OrderedUtc { get; set; } = DateTime.UtcNow;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
