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

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            List<string> shoppingList = new List<string>();
            string? input;

            static void PrintList(List<string> list)
            {
                Console.Clear();
                Console.WriteLine("Lista: ");
                Console.WriteLine(string.Join(", ", list));
            }

            while (true)
            {
                Console.Write("Podaj produkt: ");
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Clear();
                    Console.WriteLine("Nie podano produktu.");
                    continue;
                }

                if (shoppingList.Contains(input))
                {
                    Console.WriteLine("Już jest na liście.");
                    continue;
                }

                if (input[0] == '-')
                {
                    var inputToRemove = input.Substring(1);
                    shoppingList.Remove(inputToRemove);

                    PrintList(shoppingList);
                    continue;
                }

                shoppingList.Add(input);

                PrintList(shoppingList);
            }
        }

        static void PrintList(List<string> list)
        {
            Console.Clear();
            Console.WriteLine("Lista: ");
            Console.WriteLine(string.Join(", ", list));
        }

        public static void ArrayDemo()
        {
            int[] numbers = { 5, 2, 8, 1, 9 };

            //numbers.Length

            Array.Sort(numbers);
            Array.Reverse(numbers);

            Array.IndexOf(numbers, 8);
            Array.Exists(numbers, n => n > 7);
            Array.Find(numbers, n => n > 7);
            Array.FindAll(numbers, n => n > 3);

            Array.Fill(numbers, 0);
            Array.Resize(ref numbers, 10);
            //Array.Copy(source, dest, 3);

            string.Join(", ", numbers);

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            int[] scores = { 72, 95, 48, 88, 61, 100, 55 };

            //Array.Sort(scores);
            //Array.Reverse(scores);

            //bool is100 = Array.Exists(scores, s => s == 100);

            int[] aboveScores = Array.FindAll(scores, s => s < 60);
            string scoresString = string.Join(", ", aboveScores);
            Console.WriteLine(scoresString);

            int[] a = { 1, 2, 3 };
            int[] b = a;
            b[0] = 99;

            Console.WriteLine(a[0]);   // 99!!!!!!!!

            int[] c = (int[])a.Clone();
        }

        public static Dictionary<string, int> CountWords(string text)
        {
            Dictionary<string, int> sentance = new Dictionary<string, int>();

            string[] splittedSentance = text.Split(new char[0], StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in splittedSentance)
            {
                if (sentance.ContainsKey(word))
                {
                    sentance[word] = sentance[word] + 1;
                }
                else
                {
                    sentance.Add(word, 1);
                }
            }

            return sentance;
        }

        public static void DictionaryDemo()
        {
            Dictionary<string, decimal> prices = new Dictionary<string, decimal>();
           
            prices.Add("mleko", 3.50m);
            prices["chleb"] = 5.00m;
            prices["mleko"] = 3.99m;


            decimal p = prices["mleko"];
            prices.TryGetValue("masło", out decimal butter);


            prices.ContainsKey("mleko");
            prices.ContainsValue(5.00m);
            //prices.Count;

            prices.Remove("chleb");
            prices.Clear();


            foreach (var pair in prices)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value} zł");
            }

            //prices.Keys;
            //prices.Values;

            //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            Console.Write("Podaj zdanie: ");
            string input = Console.ReadLine() ?? "";
            input = input.ToLower();


            Dictionary<string, int> dictonaryForDisplay = CountWords(input);

            foreach (var pair in dictonaryForDisplay)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}
