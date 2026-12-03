namespace test.Classes
{
    internal class Product
    {
        public string Name { get; set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }
        public static int Count { get; private set; }
        public ProductCategory Category { get; set; }


        public Product(string name, decimal price, int quantity, ProductCategory category)
        {
            Name = name;
            ChangePrice(price);
            ChangeQuantity(quantity);
            CreatedCount();
            Category = category;
        }

        public Product(string name, decimal price, ProductCategory category) : this(name, price, 1, category)
        {
             
        }
        
        public void ChangeQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Ilość musi być większa od zera.");

            Quantity = newQuantity;
        }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Cena nie może być ujemna");

            Price = newPrice;
        }

        public decimal TotalPrice => Price * Quantity;
        

        public override string ToString()
        {
            return $"{Name} x{Quantity} = {TotalPrice:F2} zł";
        }

        private static void CreatedCount()
        {
            Count++;
        }
    }
} 