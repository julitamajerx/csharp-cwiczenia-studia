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
    }
}
