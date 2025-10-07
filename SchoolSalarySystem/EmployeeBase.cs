using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSalarySystem
{
    abstract class EmployeeBase
    {
        //private int _basesalary;

        public string Name { get; private set; }
        public double BaseSalary
        {
            get;
            //{
            //    return _basesalary;
            //}
            private set;
            //{
            //    if (value < 0)
            //    {
            //        Console.WriteLine("Base salary can't be less than 0, setting salary to 0");
            //        _basesalary = 0;
            //    }
            //    else
            //    {
            //        _basesalary = value;
            //    }
            //}
        }
        public string EmployeeLevel { get; private set; }

        public EmployeeBase(string name, double salary, string employeeLevel)
        {
            Name = name;
            BaseSalary = salary;
            EmployeeLevel = employeeLevel;
        }


        public void ChangeSalary(int value)
        {
            if (value < 0)
            {
                Console.WriteLine("Base salary can't be less than 0, setting salary to 0");
                BaseSalary = 0;
            }
            else
            {
                BaseSalary = value;
            }
        }

        public abstract string DisplayRoleDetails();
        public abstract double CalculateSalary();
        

        


    }
}
