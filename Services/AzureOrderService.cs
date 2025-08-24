using Azure.Data.Tables;
using abcretailapp.Models;

namespace abcretailapp.Services
{
    public class AzureOrderService
    {
        private readonly TableClient _table;
        public AzureOrderService(TableServiceClient tsc, string tableName = "PlacedOrders")
        {
            _table = tsc.GetTableClient(tableName);
            _table.CreateIfNotExists();
        }

        public IEnumerable<PlacedOrderEntity> List() =>
            _table.Query<PlacedOrderEntity>(o => o.PartitionKey == "Retail")
                  .OrderByDescending(o => o.OrderedUtc);

        public Task AddAsync(PlacedOrderEntity o) => _table.AddEntityAsync(o);
    }
}
