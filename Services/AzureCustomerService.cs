using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure;
using Azure.Data.Tables;
using abcretailapp.Models;

namespace abcretailapp.Services
{

    public class AzureCustomerService
    {
        private readonly TableClient _table;
        private const string DefaultPartitionKey = "Retail";

        public AzureCustomerService(TableServiceClient tableServiceClient, string tableName = "Customers")
        {
            _table = tableServiceClient.GetTableClient(tableName);
            _table.CreateIfNotExists();
        }

    
        public IEnumerable<CustomerEntity> List()
        {
            return _table
                .Query<CustomerEntity>(c => c.PartitionKey == DefaultPartitionKey)
                .OrderBy(c => c.Name);
        }

      
        public async Task<CustomerEntity?> GetAsync(string rowKey)
        {
            try
            {
                var resp = await _table.GetEntityAsync<CustomerEntity>(DefaultPartitionKey, rowKey);
                return resp.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task AddAsync(CustomerEntity c)
        {
            c.PartitionKey = DefaultPartitionKey;
            if (string.IsNullOrWhiteSpace(c.RowKey))
                c.RowKey = Guid.NewGuid().ToString("N");

            await _table.AddEntityAsync(c);
        }

        public async Task UpdateAsync(CustomerEntity c)
        {
            c.PartitionKey = DefaultPartitionKey; 
            await _table.UpdateEntityAsync(c, ETag.All, TableUpdateMode.Replace);
        }

        public async Task DeleteAsync(string rowKey)
        {
            try
            {
                await _table.DeleteEntityAsync(DefaultPartitionKey, rowKey);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                
            }
        }

        /// <summary>
        /// Convenience method to add 5 demo customers (for rubric evidence).
        /// </summary>
        public async Task SeedAsync()
        {
            var demo = new[]
            {
                new CustomerEntity { Name="Nosipho Majola",    Email="nosipho@gmail.com",     Phone="071-000-0001", Region="Gauteng" },
                new CustomerEntity { Name="Nkanyiso Dlamini",  Email="nkanyiso@outlook.com",  Phone="071-000-0002", Region="KZN" },
                new CustomerEntity { Name="Nqobile Matiwane",  Email="nqobile@hotmail.com",   Phone="071-000-0003", Region="Western Cape" },
                new CustomerEntity { Name="Nomfundo Nzuza",    Email="nomfundo@gmail.com",    Phone="071-000-0004", Region="Eastern Cape" },
                new CustomerEntity { Name="Mvelo Khumalo",     Email="mvelo@icloud.com",      Phone="071-000-0005", Region="Mpumalanga" },
            };

            foreach (var c in demo)
                await AddAsync(c);
        }

        // -------- Optional helpers (use if you add search later) --------

        public IEnumerable<CustomerEntity> SearchByName(string term)
        {
            term = term?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(term))
                return List();

            return _table.Query<CustomerEntity>(
                        c => c.PartitionKey == DefaultPartitionKey && c.Name.Contains(term))
                        .OrderBy(c => c.Name);
        }

        public CustomerEntity? GetByEmail(string email)
        {
            email = email?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(email)) return null;

            return _table.Query<CustomerEntity>(
                        c => c.PartitionKey == DefaultPartitionKey && c.Email == email)
                        .FirstOrDefault();
        }
    }
}
