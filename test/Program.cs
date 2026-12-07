using System.Diagnostics;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using static test.CastingAndConversionsExercises;
using static test.StringExercises;
using test.Classes;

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

Product? highestTotalPrice =  products.MaxBy(p => p.TotalPrice);
//=======================================================================



Console.WriteLine();
Console.ReadKey();

