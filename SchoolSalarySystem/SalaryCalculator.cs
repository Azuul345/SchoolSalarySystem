using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    internal static class SalaryCalculator
    {
        private static double tax = 0.30;
        

        public static double ApplyingTax(double TotalSalary)
        {
            // netto = brutto - brutto × skattesats
            double netto = TotalSalary - (TotalSalary * tax);
            return netto;
        }

        public static double AddingBonus(string level ,double salary) 
        {
            if(level == "Senior")
            {
                salary += 5000;
            }
            return salary;
        }

        public static double CalculateTotalSalarySum(string level,double totalSalary)
        {
            totalSalary = AddingBonus(level, totalSalary);
            totalSalary = ApplyingTax(totalSalary);
            return totalSalary;

        }

        public static void ChangeTaxRate()
        {
            Console.WriteLine($"Current tax rate is currently: {tax}");
            Console.WriteLine("What would you like to change tax rate to? Or press 9 to go back \nUse 0.(amount)");
            bool settingTax = true;
            while (settingTax)
            {
                double newTax = double.Parse(Console.ReadLine(),System.Globalization.CultureInfo.InvariantCulture);
                if (newTax == 9)
                {
                    break;
                }
                else if (newTax > 1)
                {
                    Console.WriteLine("Unable to change tax. Use 0.(Amount)");
                    continue;
                }
                else
                {
                    tax = newTax;
                    settingTax = false;
                }
            }
        }

    }
}
