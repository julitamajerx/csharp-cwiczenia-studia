using System.Globalization;

namespace test
{
    internal class CastingAndConversionsExercises
    {
        public static int ReadNumber()
        {
            while (true)
            {
                Console.WriteLine("Podaj liczbe: ");

                string? input = Console.ReadLine();
                bool outcome = int.TryParse(input, out int number);

                if (outcome)
                    return number;

                else
                    Console.WriteLine("To nie jest liczba.");
            }
        }

        public static double Percent(int part, int total)
        {
            double dblTotal = (double)total;
            return part / dblTotal * 100;
        }

        public static int SumDigits(string text)
        {
            char[] digits = text.ToCharArray();
            int summedNumbers = 0;

            for (int i = 0; i < digits.Length; i++)
            {
                summedNumbers += (int)char.GetNumericValue(digits[i]);
            }

            return summedNumbers;
        }

        public static double ReadDecimalNumber()
        {
            while (true)
            {
                Console.Write("Podaj liczbę: ");
                string? input = Console.ReadLine();

                input = input?.Replace(',', '.');

                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                    return number;

                Console.WriteLine("To nie jest poprawna liczba.");
            }
        }
    }
}
