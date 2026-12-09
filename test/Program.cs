using System.Net.Http.Json;
using System.Text.Json;
using test;

static async Task<string> LoadAsync(string path)
{
    string text = await File.ReadAllTextAsync(path);
    return text;
}

string content = await LoadAsync("todo.json");

HttpClient client = new HttpClient();

string json = await client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/1");
Console.WriteLine(json);

Todo? todo = await client.GetFromJsonAsync<Todo>("https://jsonplaceholder.typicode.com/todos/1");
string checkbox = todo.Completed ? "[x]" : "[ ]";
string dateFormat = "dd.MM.yyyy";
Console.WriteLine($"{checkbox} {todo.Title}");

List<Todo> todos = await client.GetFromJsonAsync<List<Todo>>("https://jsonplaceholder.typicode.com/todos");
int doneCount = todos.Count(t => t.Completed);
Console.WriteLine(doneCount);

Task<string> t1 = client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/1");
Task<string> t2 = client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/2");
Task<string> t3 = client.GetStringAsync("https://jsonplaceholder.typicode.com/todos/3");

string[] results = await Task.WhenAll(t1, t2, t3);

foreach (string json2 in results)
    Console.WriteLine(json2);



Console.ReadKey();

