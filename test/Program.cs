using System.Diagnostics;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using static test.CastingAndConversionsExercises;
using static test.StringExercises;
using test.Classes;

List<Employee> employees = new List<Employee>
{
    new Employee("Ola", 8000),
    new Manager("Kasia", 10000, 3000),
    new Intern("Tomek", 6000)
};

foreach (Employee e in employees)
{
    Console.WriteLine($"{e.Name}: {e.CalculateSalary():F2} zł");
}

Console.WriteLine(Employee.TotalSalary(employees));

Console.ReadKey();

