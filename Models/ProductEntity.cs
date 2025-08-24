using Azure;
using Azure.Data.Tables;

namespace abcretailapp.Models
{
    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Retail";
        public string RowKey { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "";
        public double Cost { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }   
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }

}
