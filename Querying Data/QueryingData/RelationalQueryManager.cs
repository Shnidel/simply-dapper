using Dapper;
using Microsoft.Data.SqlClient;
using Querying_Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Querying_Data.QueryingData
{
    public class RelationalQueryManager
    {
        public async Task<IEnumerable<SalesOrder>> GetOrdersWithDetailsAsync(int minimumAmount)
        {
            using var connection = new SqlConnection(Config.ConnectionString);

            var sql = @"
                            Select 
	                            soh.SalesOrderID, soh.OrderDate, soh.TotalDue, sd.SalesOrderDetailID, sd.ProductID, sd.OrderQty, sd.LineTotal  
                            From SalesLT.SalesOrderHeader soh
                            Join SalesLT.SalesOrderDetail sd ON soh.SalesOrderID = sd.SalesOrderID 
                            Where soh.TotalDue > @MinimumAmount;
                        ";

            var orders = await connection.QueryAsync<SalesOrder, SalesOrderDetail, SalesOrder>(
                sql,
                (order, detail) =>
                {
                    order.OrderDetails = order.OrderDetails ?? new List<SalesOrderDetail>();
                    order.OrderDetails.Add(detail);
                    return order;
                }, 
                new { MinimumAmount = minimumAmount },
                splitOn: "SalesOrderDetailID"
            );

            return orders;
        }
    }
}
