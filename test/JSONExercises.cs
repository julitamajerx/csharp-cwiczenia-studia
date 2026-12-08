using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace test
{
    internal class JSONExercises
    {
        public void JSONDemo()
        {
            string dirPath = @"C:\Users\julit\Documents\json test";
            string filePath = Path.Combine(dirPath, "todo.json");

            Directory.CreateDirectory(dirPath);

            List<TodoItem> todoItems = new List<TodoItem>
            {
                new TodoItem("Zrobić zakupy.", false, new DateTime(2026, 12, 8)),
                new TodoItem("Poćwiczyć C#", true, new DateTime(2026, 12, 7)),
                new TodoItem("Ćwiczenia siłowe", false, new DateTime(2026, 12, 10)),
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            options.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

            string json = JsonSerializer.Serialize(todoItems, options);

            File.WriteAllText(filePath, json);

            //==========================================================

            List<TodoItem> result = new List<TodoItem>();

            if (File.Exists(filePath))
            {
                string loaded = File.ReadAllText(filePath);
                result = JsonSerializer.Deserialize<List<TodoItem>>(loaded) ?? new List<TodoItem>();
            }


            foreach (TodoItem item in result)
            {
                string checkbox = item.IsDone ? "[x]" : "[ ]";
                string dateFormat = "dd.MM.yyyy";
                Console.WriteLine($"{checkbox} {item.Title} ({item.CreatedAt.ToString(dateFormat)})");
            }
        }
    }
}
