using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kpr_portable
{
    public class OrderItem : Item
    {
        public bool doneItem { get; set; } = false;

        public OrderItem() { }

        public OrderItem(string name, decimal price, decimal quantity) : base(name, price, quantity)
        {
        }

        public void checkDone() => doneItem = !doneItem;
    }
    public class OrderObject
    {
        public decimal tableNum { get; set; }
        public decimal orderNum { get; set; }
        public bool doneOrder { get; set; } = false;
        public List<OrderItem> items { get; set; } = new List<OrderItem>();
        public OrderObject() { }
        public OrderObject(decimal table, List<Item> list, decimal orderNum)
        {
            tableNum = table;
            foreach (var item in list)
            {
                items.Add(new OrderItem(item.getName(), item.getPrice(), item.getQuant()));
            }

            this.orderNum = orderNum;
        }
        public void getCheck()
        {
            doneOrder = true;
            foreach (OrderItem item in items)
                if (!item.doneItem)
                    doneOrder = false;

        }
    }
}
