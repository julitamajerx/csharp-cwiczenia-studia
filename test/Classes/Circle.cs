using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Circle : Shape
    {
        public double Radius { get; }
        private const double pi = Math.PI;

        public Circle (double radius)
        {
            Radius = ValidatePositive(radius, "Promień");
        }

        public override double Area() => pi * Math.Pow(Radius, 2);

        public override double Perimeter() => 2 * pi * Radius;
    }
}
