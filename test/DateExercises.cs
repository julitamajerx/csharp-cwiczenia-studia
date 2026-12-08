using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace test
{
    internal class DateExercises
    {
        public void DateDemo()
        {
            DateTime today = DateTime.Today;
            DateTime xmas = new DateTime(2026, 12, 24);

            TimeSpan diff = xmas - today;
            //Console.WriteLine(diff.Days);

            static int CalculateAge(DateTime birthDate)
            {
                DateTime today = DateTime.Today;

                int age = today.Year - birthDate.Year;
                DateTime birthdayThisYear = birthDate.AddYears(age);

                if (birthdayThisYear > today)
                    return age - 1;

                return age;
            }

            DateTime birthDate = new DateTime(2000, 12, 24);
            //Console.WriteLine(CalculateAge(birthDate));

            string? input = Console.ReadLine();

            if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime userDate))
                Console.WriteLine(userDate.DayOfWeek);
        }
    }
}
