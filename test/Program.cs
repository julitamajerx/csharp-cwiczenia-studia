using System.Diagnostics;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using static test.CastingAndConversionsExercises;
using static test.StringExercises;
using test.Classes;

List<Shape> shapes = new List<Shape>
{
    new Rectangle(20, 15),
    new Circle(10)
};

foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.Describe());
}

Console.ReadKey();

