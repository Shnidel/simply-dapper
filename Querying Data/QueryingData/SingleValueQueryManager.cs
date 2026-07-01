using Dapper;
using Microsoft.Data.SqlClient;

namespace Querying_Data.QueryingData;

public class SingleValueQueryManager
{
    public async Task<int> GetTotalCustomerAsync()
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Select Count(*) From SalesLT.Customer;";
        var count = await connection.ExecuteScalarAsync<int>(sql);

        return count;
    }

    public async Task<string> GetCustomerLastname(int customerId)
    {
        using var connection = new SqlConnection(Config.ConnectionString);
        var sql = "Select LastName From SalesLT.Customer Where CustomerId = @customerId";
        var lastName = await connection.ExecuteScalarAsync<string>(sql, new { customerId });

        return lastName;
    }
}