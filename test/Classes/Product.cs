namespace test.Classes
{
    internal class Product
    {
        public string Name { get; set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public Product(string name, decimal price, int quantity)
        {
            Name = name;
            ChangePrice(price);
            ChangeQuantity(quantity);
        }
        
        public void ChangeQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Ilość nie może być ujemna.");

            Quantity = newQuantity;
        }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Cena nie może być ujemna");

            Price = newPrice;
        }

        public decimal TotalPrice()
        {
            return Price * Quantity;
        }

        public override string ToString()
        {
            return $"{Name} x{Quantity} = {TotalPrice():F2} zł";
        }
    }
} 