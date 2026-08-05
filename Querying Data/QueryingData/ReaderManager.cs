using Dapper;
using Microsoft.Data.SqlClient;

namespace Querying_Data.QueryingData;

public class ReaderManager
{
    public async Task PrintOrderOverMinAmount(int minimumAmount)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = @"
                    Select SalesOrderID, OrderDate, TotalDue, Comment 
                    From SalesLT.SalesOrderHeader 
                    Where TotalDue > @minAmount";

        using var reader = await connection.ExecuteReaderAsync(sql, new { minAmount = minimumAmount });

        while (await reader.ReadAsync())
        {
            var orderId = reader.GetInt32(0);
            var orderDate = reader.GetDateTime(1);
            var totalDue = reader.GetDecimal(2);
            string? comment = !reader.IsDBNull(3) ? reader.GetString(3) : null;

            Console.WriteLine($"Order {orderId} on {orderDate} - Total: {totalDue:C}, Comment: {comment ?? "[none]"}");
        }
    }
}