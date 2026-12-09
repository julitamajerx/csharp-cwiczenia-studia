using System;
using System.Collections.Generic;
using System.Text;
using test.Classes;

namespace test
{
    internal class FuncActionEventExercises
    {
        public void ActFuncEventDemo()
        {
            Func<int, int> square = x => x * x;
            Func<string, int> length = x => x.Length;

            Action sayHi = () => Console.WriteLine("Hej!");

            Func<decimal, decimal> addVat = v => v + (v * 0.23m);
            Func<Product, string> describe = p => $"{p.Name}: {p.Price}";

            static void DoTwice(Action action)
            {
                action.Invoke();
                action.Invoke();
            }

            static int Apply(int number, Func<int, int> operation)
            {
                return operation(number);
            }

            static void TooExpensive(decimal price)
            {
                if (price > 40)
                    Console.WriteLine("Uwaga, drogi produkt!");
            }

            Receipt receipt = new Receipt();
            receipt.ProductAdded += p => Console.WriteLine($"Dodano: {p.Name}");
            receipt.ProductAdded += p => TooExpensive(p.TotalPrice);
            receipt.AddProduct(new Product("Kawa", 15, 6, ProductCategory.Drink));
        }
    }
}
