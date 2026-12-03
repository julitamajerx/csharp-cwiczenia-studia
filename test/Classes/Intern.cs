using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Intern : Employee
    {
        public Intern (string name, decimal baseSalary) : base(name, baseSalary)
        {
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary / 2;
        }
    }
}
