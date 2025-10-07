using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    internal class Employee : EmployeeBase
    {
        

        public double TotalSalary { get; private set; }

        public Employee(string name, double salary, string employeeLevel) : base(name, salary, employeeLevel)
        {
        }



        public static void FindEmplyeeByName(List<EmployeeBase> employees)
        {
            Console.WriteLine("Enter name of the employee you want to find");
            string name = Console.ReadLine();
            Employee emp = null; 
            foreach(Employee e in employees)
            {
                if(e.Name == name)
                {
                    emp = e;
                }
            }
            if (emp != null)
            {
                Console.WriteLine($"{emp.Name} Salary {emp.BaseSalary}. Level: {emp.EmployeeLevel}");
            }
            else
            {
                Console.WriteLine("Emplyee not found");
            }
        }

        public override double CalculateSalary()
        {
            double totalSalary = SalaryCalculator.CalculateTotalSalarySum(EmployeeLevel, BaseSalary);
            TotalSalary = totalSalary;
            return totalSalary;
        }

        public override string DisplayRoleDetails()
        {
            return "no special roll yet";
        }


    }
}
