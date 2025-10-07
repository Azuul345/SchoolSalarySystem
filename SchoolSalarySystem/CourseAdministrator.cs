using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem 
{
    internal class CourseAdministrator : EmployeeBase
    {
        public double TotalSalary { get; private set; }
        public int ActiveCourses { get; private set; }

        public CourseAdministrator(string name, double salary, string employeeLevel, int activeCourses) : base(name, salary, employeeLevel)
        {
            ActiveCourses = activeCourses;
        }

        public override double CalculateSalary()
        {
            double totalSalary = SalaryCalculator.CalculateTotalSalarySum(EmployeeLevel, BaseSalary);
            TotalSalary = totalSalary;
            return totalSalary;
        }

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
            return $"Name: {Name}. Position: Course Administrator. \nGross salary: {BaseSalary}kr. {IfBonus()}" +
                $"Net Salary: {CalculateSalary()} a month.";
        }

        public override string DisplayRoleDetails()
        {
            return $"{Name} is in charge of {ActiveCourses} Active Courses";
        }
    }
}
