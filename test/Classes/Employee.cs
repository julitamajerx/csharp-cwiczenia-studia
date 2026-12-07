using System;
using System.Collections.Generic;
using System.Text;

namespace test.Classes
{
    internal class Employee : IPayable
    {
        public string Name { get; set; }
        public decimal BaseSalary { get; private set; }

        public Employee(string name, decimal baseSalary)
        {
            Name = name;
            SetSalary(baseSalary);
        }

        protected void SetSalary(decimal salary) 
        {
            if (salary <= 0)
                throw new ArgumentException("Pensja musi być większa od zera.");

            BaseSalary = salary;
        }

        public virtual decimal CalculateSalary()
        {
            return BaseSalary;
        }

        public static decimal TotalSalary(List<Employee> employees)
        {
            decimal total = 0;
            foreach (Employee employee in employees)
            {
                total += employee.CalculateSalary();
            }
            return total;
        }

        public decimal GetPaymentAmount()
        {
            return CalculateSalary();
        }
    }
}
