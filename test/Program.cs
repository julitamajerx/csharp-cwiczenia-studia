using System.Diagnostics;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using static test.CastingAndConversionsExercises;
using static test.StringExercises;
using test.Classes;

Receipt receipt = new Receipt();
try
{
    receipt.AddProduct(new Product("Kawa", 15, -3, ProductCategory.Drink));
    receipt.AddProduct(new Product("Jajka", 12, 2, ProductCategory.Food));
}
catch(ArgumentException e)
{
    Console.WriteLine(e.Message.ToString());
}

receipt.Print();

Console.ReadKey();

