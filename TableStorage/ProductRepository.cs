using Azure;
using Azure.Data.Tables;

namespace TableStorage
{
    public class ProductRepository
    {
        private readonly TableClient _client;

        public ProductRepository(TableClient client)
        {
            _client = client;
        }

        public async Task InsertOrReplaceProductAsync()
        {
            Product entity = new()
            {
                RowKey = "aaaaaaaa-0000-1111-2222-bbbbbbbbbbbb",
                PartitionKey = "gear-surf-surfboards",
                Name = "Surfboard",
                Quantity = 10,
                Price = 300.00m,
                Clearance = true
            };

            Response response = await _client.UpsertEntityAsync<Product>(
                entity: entity,
                mode: TableUpdateMode.Replace
            );
        }
    }
}