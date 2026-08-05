using Dapper;
using Microsoft.Data.SqlClient;

namespace Querying_Data.NonQueryOperations;

public class DataUpdateManager
{
    public void SoftDeleteProduct(int productId)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Update SalesLT.Product Set IsDeleted = 1 Where ProductId = @productId;";
        connection.Execute(sql, new { productId = productId });
    }
}