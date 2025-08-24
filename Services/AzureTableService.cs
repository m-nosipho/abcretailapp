using Azure.Data.Tables;
using abcretailapp.Models;

namespace abcretailapp.Services
{
    public class AzureTableService
    {
        private readonly TableClient _table;

        public AzureTableService(TableServiceClient serviceClient, string tableName)
        {
            _table = serviceClient.GetTableClient(tableName);
            _table.CreateIfNotExists();
        }

        public async Task AddAsync(CustomerEntity entity) => await _table.AddEntityAsync(entity);

        public IEnumerable<CustomerEntity> List() => _table.Query<CustomerEntity>();

        public async Task DeleteAsync(string partitionKey, string rowKey) =>
            await _table.DeleteEntityAsync(partitionKey, rowKey);
    }
}
