using System;
using System.Collections.Generic;
using System.Text;

namespace test
{
    internal class CollectionsExercises
    {
        public static void ListDemo()
        {
            List<string> fruits = new List<string>();
            List<int> numbers = new List<int> { 5, 2, 8 };

            fruits.Add("jabłko");
            fruits.AddRange(new[] { "gruszka", "śliwka" });
            fruits.Insert(0, "banan");

            fruits.Remove("gruszka");
            fruits.RemoveAt(0);
            fruits.RemoveAll(f => f.StartsWith("ś"));

            Console.WriteLine(fruits.Count);
            Console.WriteLine(fruits.Contains("jabłko"));
            Console.WriteLine(fruits.IndexOf("jabłko"));
            Console.WriteLine(fruits.Find(f => f.Length > 5));
            Console.WriteLine(string.Join(", ", fruits.FindAll(f => f.Length > 5)));
            Console.WriteLine(fruits.Exists(f => f == "banan"));

            fruits.Sort();
            fruits.Reverse();

            Console.WriteLine(fruits[0]);
            Console.WriteLine(string.Join(", ", fruits));
            Console.WriteLine(string.Join(", ", numbers));

            fruits.Clear();
            Console.WriteLine(fruits.Count);
        }
    }
}
