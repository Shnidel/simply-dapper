using Dapper;
using Microsoft.Data.SqlClient;
using Querying_Data.Models;

namespace Querying_Data.QueryingData;

public class StoredProcedureManager
{
  public async Task<IEnumerable<SalesOrder>> GetOrdersByCustomerAsync(int customerId)
  {
    using var connection = new SqlConnection(Config.ConnectionString);
    var orders = await connection.QueryAsync<SalesOrder>("SalesLT.GetOrdersByCustomer", new { customerId }, commandType: System.Data.CommandType.StoredProcedure);
    return orders;
  }
}