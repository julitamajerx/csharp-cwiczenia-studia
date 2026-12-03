using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Receipt
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product) 
        {
            products.Add(product);
        }

        public decimal Total()
        {
            decimal sum = 0;

            foreach (Product product in products)
            {
                sum = sum + product.TotalPrice();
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
            Console.WriteLine($"Suma: {Total():F2} zł");

        }
    }
}
