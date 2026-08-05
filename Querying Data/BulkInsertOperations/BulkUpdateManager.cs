using Microsoft.Data.SqlClient;
using Querying_Data.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Z.Dapper.Plus;

namespace Querying_Data.BulkInsertOperations
{
    public class BulkUpdateManager
    {
        public async Task BulkUpdateProductsAsync(List<Product> products)
        {
            using var connection = new SqlConnection(Config.ConnectionString);
            await connection.BulkUpdateAsync(products);
        }
    }
}
