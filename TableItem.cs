using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kpr_portable
{
    public class TableItem
    {
        public decimal numTable { get; set; } 

        public string tableName { get; set; }

        public List<OrderObject> orders { get; set; } = new List<OrderObject>(); 
        
        public decimal newOrderNum()
        {
            return orders.Count + 1;
        }
        public void addOrder(OrderObject list)
        {
            orders.Add(list);
        }
    }
}
