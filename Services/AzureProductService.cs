using Azure;
using Azure.Data.Tables;
using abcretailapp.Models;

public class AzureProductService
{
    private readonly TableClient _table;
    private const string DefaultPartitionKey = "Retail";

    public AzureProductService(TableServiceClient tsc, string tableName = "Products")
    {
        _table = tsc.GetTableClient(tableName);
        _table.CreateIfNotExists();
    }

    public IEnumerable<ProductEntity> List() =>
        _table.Query<ProductEntity>(p => p.PartitionKey == DefaultPartitionKey)
              .OrderBy(p => p.Name);

    public ProductEntity? Get(string rowKey)
    {
        try { return _table.GetEntity<ProductEntity>(DefaultPartitionKey, rowKey).Value; }
        catch (RequestFailedException ex) when (ex.Status == 404) { return null; }
    }

    public async Task AddAsync(ProductEntity p)
    {
        p.PartitionKey = DefaultPartitionKey;
        if (string.IsNullOrWhiteSpace(p.RowKey))
            p.RowKey = Guid.NewGuid().ToString("N");
        await _table.AddEntityAsync(p);
    }

    public async Task UpdateAsync(ProductEntity p)
    {
        p.PartitionKey = DefaultPartitionKey;                 // keep PK consistent
        await _table.UpdateEntityAsync(p, ETag.All, TableUpdateMode.Replace);
    }

    public async Task DeleteAsync(string rowKey)
    {
        try { await _table.DeleteEntityAsync(DefaultPartitionKey, rowKey); }
        catch (RequestFailedException ex) when (ex.Status == 404) { /* ignore */ }
    }
}
