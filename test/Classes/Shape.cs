using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal abstract class Shape
    {
        public abstract double Area();
        public abstract double Perimeter();
        public string Describe()
        {
            return $"Pole: {Area():F2}, obwód {Perimeter():F2}";
        }

        protected static double ValidatePositive(double number, string name)
        {
            if (number <= 0)
                throw new ArgumentException($"{name}: wartość musi być większa od zera.");

            return number;
        }
    }
}
