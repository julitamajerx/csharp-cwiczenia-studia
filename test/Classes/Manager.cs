using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Manager : Employee
    {
        public decimal Bonus { get; private set; }

        public Manager(string name, decimal baseSalary, decimal bonus): base(name, baseSalary) 
        {
            SetBonus(bonus);
        }

        private void SetBonus(decimal bonus)
        {
            if (bonus < 0)
                throw new ArgumentException("Bonus nie może być mniejsze od zera.");

            Bonus = bonus;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + Bonus;
        }
    }
}
