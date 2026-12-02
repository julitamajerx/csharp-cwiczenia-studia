namespace test
{
    internal class FileExcercises
    {
        public string path = @"C:\Users\majer\Documents\notatki.txt";
        public static void PrintNotes(string path)
        {
            if (!File.Exists(path))
                return;

            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }

        }

        //Console.WriteLine("Napisz notatkę:");

        //string? note = Console.ReadLine();

        //try
        //{
        //    File.AppendAllText(path, note + Environment.NewLine);
        //}
        //catch (IOException ex)
        //{
        //    Console.WriteLine($"Nie udało się zapisać: {ex.Message}");
        //}
        //catch (UnauthorizedAccessException)
        //{
        //    Console.WriteLine("Brak dostępu do pliku.");
        //}

        //PrintNotes(path);

        //string dirPath = @"C:\dane";
        //string shoppingFile = "zakupy.txt";
        //string exercisesFile = "zadania.txt";

        //Directory.CreateDirectory(dirPath);

        //string shoppingPath = Path.Combine(dirPath, shoppingFile);
        //        string exercisesPath = Path.Combine(dirPath, exercisesFile);

        //using (var writer = new StreamWriter(shoppingPath))
        //{
        //    writer.WriteLine("jajka");
        //    writer.WriteLine("mleko owsiane");
        //    writer.WriteLine("awokado");
        //}

        //using (var writer = new StreamWriter(exercisesPath))
        //{
        //    writer.WriteLine("konwersje");
        //    writer.WriteLine("operacje na stringach");
        //    writer.WriteLine("klasy i obiekty");
        //    writer.WriteLine("tablice");
        //    writer.WriteLine("LINQ");
        //}

        public static void PrintLineCount(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            {
                int counter = 0;
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string? line;

                while ((line = reader.ReadLine()) != null)
                {
                    counter++;
                }

                Console.WriteLine($"{fileName}: {counter} linii");
            }
        }

        public static void ReadDir(string dirPath)
        {
            string[] files = Directory.GetFiles(dirPath, "*.txt");

            foreach (string file in files)
            {
                PrintLineCount(file);
            }
        }

        //ReadDir(dirPath); 
    }
}
