using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    internal class Teacher : EmployeeBase
    {
        public double TotalSalary {  get; private set; }

        public string Subject { get; private set; }

        public int ClassesPerWeek { get; private set; }

        public Teacher(string name, double salary, string employeeLevel, string subject, int classesperWeek) 
            : base(name, salary, employeeLevel)
        {
            Subject = subject;
            ClassesPerWeek = classesperWeek;
        }



        public override double CalculateSalary()
        {
            double totalSalary = SalaryCalculator.CalculateTotalSalarySum(EmployeeLevel, BaseSalary);
            TotalSalary = totalSalary;
            return totalSalary;
        }

        //public string ifBonus = null;

        private string IfBonus()
        {
            if(EmployeeLevel == "Senior")
            {
                return "+ Senior bonus of 5000 kr ";
            }
            return null;
        }

        public override string ToString()
        {
            return $"Name: {Name}. Position: Teacher. \nGross salary: {BaseSalary}kr. {IfBonus()}" +
                $"Net Salary: {CalculateSalary()} a month.";
        }

        public override string DisplayRoleDetails()
        {
            return $"{Name} is teching {Subject} {ClassesPerWeek} times a week";
        }
    }
}
