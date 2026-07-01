using Dapper;
using Microsoft.Data.SqlClient;
using Querying_Data.Models;

namespace Querying_Data.QueryingData;

public class MultipleRowQueryManager
{
    public async Task<IEnumerable<ProductPartial>> GetProductsByColourAsync(string colour)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Select * From SalesLT.Product Where Color = @color";
        var products = await connection.QueryAsync<ProductPartial>(sql, new { Color = colour });

        return products;
    }

    public IEnumerable<Product> GetProductsByColour(string colour)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Select * From SalesLT.Product Where Color = @color";
        var products = connection.Query<Product>(sql, new { Color = colour });

        return products;
    }
}