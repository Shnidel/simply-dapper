namespace Querying_Data.Models;

public class SalesOrder
{
    public int SalesOrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalDue { get; set; }
    public List<SalesOrderDetail>? OrderDetails { get; set; }
}