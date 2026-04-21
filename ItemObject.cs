namespace kpr_portable
{
    public class Item
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }

        public Item() { }

        public Item(string name, decimal price)
        {
            Name = name;
            Price = price;
            Quantity = 0;
        }

        public Item(string name, decimal price, decimal quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public string getName() => Name;
        public decimal getPrice() => Price;
        public decimal getQuant() => Quantity;

        public void decAmount()
        {
            if (Quantity == 0) return;
            Quantity--;
        }

        public void addAmount() => Quantity++;
    }
}
