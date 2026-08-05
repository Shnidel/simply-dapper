using Dapper;
using Microsoft.Data.SqlClient;

namespace Querying_Data.NonQueryOperations;

public class DataRemovalManager
{
    public void DeleteProduct(int productId)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Delete From SalesLT.Product Where ProductId = @productId";
        connection.Execute(sql, new { ProductId = productId });
    }

    public void DeleteProductsFromId(int fromId)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Delete From SalesLT.Product Where ProductId >= @fromID;";
        connection.Execute(sql, new { fromID = fromId });
    }
}