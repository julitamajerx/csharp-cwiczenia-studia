using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double width, double height)
        {
            Width = ValidatePositive(width, "Szerokość");
            Height = ValidatePositive(height, "Wysokość");
        }

        public override double Area() => Width * Height;

        public override double Perimeter() => 2 * Width + 2 * Height;
    }
}
