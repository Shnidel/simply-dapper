using Dapper;
using Microsoft.Data.SqlClient;
using Querying_Data.Models;

namespace Querying_Data.QueryingData;

public class SingleRowQueryManager
{
    public async Task<Customer?> GetCumer(int customerId)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Select * From SalesLT.Customer Where CustomerId = @customerId";
        var customer = await connection.QuerySingleOrDefaultAsync<Customer>(sql, new { customerId });

        return customer;
    }
}