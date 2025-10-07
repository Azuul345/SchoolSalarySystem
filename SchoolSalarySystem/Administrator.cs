using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    internal class Administrator : EmployeeBase
    {

        public double TotalSalary { get; private set; }
        public string Department { get; private set; }

        public Administrator(string name, double salary, string employeeLevel, string department) : base(name, salary, employeeLevel)
        {
            Department = department;
        }

        public override double CalculateSalary()
        {
            double totalSalary = SalaryCalculator.CalculateTotalSalarySum(EmployeeLevel, BaseSalary);
            TotalSalary = totalSalary;
            return totalSalary;
        }

        public string ifBonus = null;



        private string IfBonus()
        {
            if (EmployeeLevel == "Senior")
            {
                return "+ Senior bonus of 5000 kr ";
            }
            return null;
        }

        public override string ToString()
        {
            return $"Name: {Name}. Position: Administrator. \nGross salary: {BaseSalary}kr. {IfBonus()}" +
                $"Net Salary: {CalculateSalary()} a month.";
        }

        public override string DisplayRoleDetails()
        {
            return $"{Name} is in charge of {Department} Department";
        }
    }
}
