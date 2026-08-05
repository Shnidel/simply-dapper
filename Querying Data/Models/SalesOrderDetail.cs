using System;
using System.Collections.Generic;
using System.Text;

namespace Querying_Data.Models
{
    public class SalesOrderDetail
    {
        public int SalesOrderDetailId { get; set; }
        public int ProductId { get; set; }
        public int OrderQty { get; set; }
        public decimal LineTotal { get; set; }
    }
}
