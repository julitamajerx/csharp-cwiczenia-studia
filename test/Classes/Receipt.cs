using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Receipt
    {
        public event Action<Product>? ProductAdded;
        private List<Product> products = new List<Product>();

        public decimal Total
        {
            get
            {
                decimal sum = 0;

                foreach (Product product in products)
                {
                    sum = sum + product.TotalPrice;
                }

                return sum;
            }
        }

        public void AddProduct(Product product) 
        {
            products.Add(product);
            ProductAdded?.Invoke(product);
        }

         public decimal TotalFor(ProductCategory category)
         {
            decimal sum = 0;

            foreach (Product product in products)
            {
                if (product.Category == category)
                    sum = sum + product.TotalPrice;
            }

            return sum;
         }

        public void Print() 
        {
            foreach (Product product in products)
            {
                Console.WriteLine(product);
            }

            Console.WriteLine("--------------------------");
            Console.WriteLine($"Suma: {Total:F2} zł");

        }
    }
}
