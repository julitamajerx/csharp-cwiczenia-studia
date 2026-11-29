using System.Text;

namespace test
{
    internal class StringExercises
    {
        public static string StringBuilderExample()
        {
            var sb = new StringBuilder();

            sb.Append("Ala");
            sb.AppendLine(" ma kota");
            sb.Insert(0, ">> ");
            sb.Replace("kota", "psa");
            sb.Remove(0, 3);
            sb[0] = 'a';

            return sb.ToString();
        }

        public static string Reverse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Nie wpisano textu";

            char[] array = text.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        public static bool IsPalindrome(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            char[] array = text.ToCharArray();
            Array.Reverse(array);

            string textToCompare = new string(array);

            text = text.ToUpper();
            textToCompare = textToCompare.ToUpper();

            return text.Equals(textToCompare) ? true : false;
        }

        public static int CountChar(string? text, char c)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            int counter = 0;

            foreach (char charToCompare in text)
            {
                if (char.ToLower(charToCompare) == char.ToLower(c))
                {
                    counter++;
                }
            }
            return counter;
        }

        public static int CountWords(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            text = text.Trim();
            string[] words = text.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            int wordCount = words.Length;

            return wordCount;
        }

        public static string Capitalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Nie wpisano tekstu.";

            text = text.Trim();

            char firstChar = text[0];
            firstChar = char.ToUpper(firstChar);

            string restOfTheSentance = text.Substring(1);

            return firstChar + restOfTheSentance;
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();

            int atIndex = email.IndexOf('@');

            if (!email.Contains('@'))
                return false;
            else if (email.StartsWith('@'))
                return false;
            else if (email.IndexOf('.', atIndex) == -1)
                return false;

            return true;
        }

        public static string Censor(string? text, string? badWord)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Brak wpisanego tekstu.";
            if (string.IsNullOrWhiteSpace(badWord))
                return "Brak wpisanego słowa.";

            StringBuilder censoredWord = new StringBuilder();

            for (int i = 0; i < badWord.Length; i++)
            {
                censoredWord.Append("*");
            }

            text = text.Replace(badWord, censoredWord.ToString());

            return text;
        }

        public static string Receipt(string product, int quantity, decimal price)
        {
            price = price * quantity;
            return $"{product} x{quantity} = {price:F2} zł";
        }
    }
}
