using System;
using System.Collections.Generic;
using System.Text;
using test.Classes;

namespace test
{
    internal class LINQExercises
    {
        public static void LinqDemo()
        {
            List<Product> products = new List<Product>
            {
                new Product("Kawa", 15, 3, ProductCategory.Drink),
                new Product("Jajka", 12, 2, ProductCategory.Food),
                new Product("Mleko owsiane", 8, 4, ProductCategory.Drink),
                new Product("Chleb", 6, 1, ProductCategory.Food),
                new Product("Płyn do naczyń", 9, 1, ProductCategory.Chemistry),
                new Product("Awokado", 7, 3, ProductCategory.Food)
            };

            Console.WriteLine(string.Join(", ", products.Where(p => p.Price > 10)));

            Console.WriteLine(string.Join(", ", products.Select(p => p.Name)));

            Console.WriteLine(string.Join(", ", products.OrderBy(p => p.Price)));
            Console.WriteLine(string.Join(", ", products.OrderByDescending(p => p.Price)));
            Console.WriteLine(string.Join(", ", products.OrderBy(p => p.Category).ThenBy(p => p.Name)));

            Console.WriteLine(products.First(p => p.Price > 10));
            Console.WriteLine(products.FirstOrDefault(p => p.Price > 10));

            Console.WriteLine(products.Any(p => p.Price > 100));
            Console.WriteLine(products.All(p => p.Quantity > 0));

            Console.WriteLine(products.Count(p => p.Category == ProductCategory.Food));
            Console.WriteLine(products.Sum(p => p.TotalPrice));
            Console.WriteLine(products.Average(p => p.Price));
            Console.WriteLine(products.Max(p => p.Price));
            Console.WriteLine(products.MaxBy(p => p.Price));

            Console.WriteLine(string.Join(", ", products.Select(p => p.Category).Distinct()));
            Console.WriteLine(string.Join(", ", products.Take(3)));
            Console.WriteLine(string.Join(", ", products.Skip(3)));
        }

        public void Exercises()
        {
            List<Product> products = new List<Product>
            {
                new Product("Kawa", 15, 3, ProductCategory.Drink),
                new Product("Jajka", 12, 2, ProductCategory.Food),
                new Product("Mleko owsiane", 8, 4, ProductCategory.Drink),
                new Product("Chleb", 6, 1, ProductCategory.Food),
                new Product("Płyn do naczyń", 9, 1, ProductCategory.Chemistry),
                new Product("Awokado", 7, 3, ProductCategory.Food)
            };

            IEnumerable<string> drinks = products
                .Where(p => p.Category == ProductCategory.Drink)
                .Select(p => p.Name);

            IEnumerable<Product> sortedByPrice = products.OrderByDescending(p => p.Price);

            int foodCount = products.Count(p => p.Category == ProductCategory.Food);

            decimal totalPrice = products.Sum(p => p.TotalPrice);

            bool anyAbove20 = products.Any(p => p.Price > 20);

            Product? highestTotalPrice = products.MaxBy(p => p.TotalPrice);
            //=======================================================================

            IEnumerable<string> sortedProductNames = products
                .Where(p => p.Category == ProductCategory.Food)
                .OrderBy(p => p.Name)
                .Select(p => p.Name);

            decimal avgDrinkPrice = products.Where(p => p.Category == ProductCategory.Drink)
                .Average(p => p.Price);

            IEnumerable<string> cheapestProducts = products
                .OrderBy(p => p.Price)
                .Take(3)
                .Select(p => p.Name);

            IEnumerable<ProductCategory> categories = products.Select(p => p.Category)
                .Distinct();

            IEnumerable<string> productsAbove20 = products.Where(p => p.TotalPrice > 20)
                .Select(p => $"{p.Name} ({p.TotalPrice:F2} zł)");
        }
    }
}
