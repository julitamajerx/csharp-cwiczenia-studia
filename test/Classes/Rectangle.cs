using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double Area() => Width * Height;

        public override double Perimeter() => 2 * Width + 2 * Height;
    }
}
