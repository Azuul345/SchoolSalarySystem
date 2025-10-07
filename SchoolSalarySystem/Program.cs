using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.IO;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
namespace SchoolSalarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string filePath = Path.Combine(AppContext.BaseDirectory, "employee.txt");
            string filePath = "employee.txt";
            List<EmployeeBase> allEmplyees = LoadAllEmplyees(filePath);


            //NOT needed after saving and loading from text file. 

            //Teacher linda = new("Linda", 14000, "Regular", "C#", 3);
            //Teacher jack = new("Jack", 15000, "Senior", "Databases", 2);
            //Teacher sebbas = new("Sebbas", 16000, "Senior", "Frontend", 4);
            //List<EmployeeBase> allEmplyees = new();

            //allEmplyees.Add(linda);
            //allEmplyees.Add(jack);
            //allEmplyees.Add(sebbas);


            bool running = true;
            while (running)
            {
                Console.WriteLine("(1): Add Employee");
                Console.WriteLine("(2): List all emplyees");
                Console.WriteLine("(3): Pay salary");
                Console.WriteLine("(4): Find employee by name");
                Console.WriteLine("(5): Remove emplyee");
                Console.WriteLine("(6): Change salary for an employee");
                Console.WriteLine("(7): See emplyee list by order Name/Salary");
                Console.WriteLine("(8): See total amount of GROSS salary to pay out for all employees");
                Console.WriteLine("(9): See total amount of NET salary to pay out for all employees");
                Console.WriteLine("(10): See GROSS, NET and amount of taxes to pay for all emplyees");
                Console.WriteLine("(11): Change tax rate for all emplyees");
                Console.WriteLine("(12): Quite");
                int choice = int.Parse(Console.ReadLine());


                switch (choice)
                {
                    case 1:
                     EmployeeBase emp = AddNewEmployee(allEmplyees);
                        break;
                    case 2:
                        foreach (EmployeeBase e in allEmplyees) 
                        {
                            Console.WriteLine(e.ToString()); 
                        }
                        break;
                    case 3:
                        //Pay Salary - task was only to showcase the option not to implement
                        break;
                    case 4:
                        Employee.FindEmplyeeByName(allEmplyees);
                        break;
                    case 5:
                        RemoveEmplyeByName(allEmplyees);
                        break;
                    case 6:
                        ChangeBaseSalary(allEmplyees);
                        break;
                    case 7:
                        SortEmployees(allEmplyees);
                        break;
                    case 8:
                        double gross;
                        GetTotalGrossSalary(allEmplyees, out gross);
                        break;
                    case 9:
                        double net;
                        GetTotalNetSalary(allEmplyees, out net);
                        break;
                    case 10:
                        CalculateTaxesForAllEmployees(allEmplyees);
                        break;
                    case 11:
                        SalaryCalculator.ChangeTaxRate();
                        break;
                    case 12:
                        SaveEmployeesToTextFile(allEmplyees, filePath);
                        //Console.WriteLine($"Saving to: {filePath}");
                        running = false;
                        break;
                                            
                }

            }
            Console.WriteLine("Press Enter to quite");
            Console.ReadKey();
        }

        

        public static List<EmployeeBase> LoadAllEmplyees(string path)
        {
            const char sep = '|';

            List<EmployeeBase> result = new();
            if (!File.Exists(path)) return null;
            using StreamReader sr = new StreamReader(path);
            
            string line;
            while((line = sr.ReadLine()) != null) 
            {
                if (line.Length == 0 || line[0] == '#') continue; 

                string[] p = line.Split(sep);  
                if (p.Length < 4) continue; 

                string type = p[0];

                if (type == "Teacher")
                {
                    string name = p[1];
                    int salary = int.Parse(p[2]);
                    string level = p[3];
                    string subject = p[4];
                    int classesPerWeek = int.Parse(p[5]);
                    result.Add(new Teacher(name, salary, level, subject, classesPerWeek));
                }
                else if(type == "Administrator")
                {
                    string name = p[1];
                    int salary = int.Parse(p[2]);
                    string level = p[3];
                    string department = p[4];
                    result.Add(new Administrator(name, salary, level, department));
                }
                else if( type == "CourseAdministrator")
                {
                    string name = p[1];
                    int salary = int.Parse(p[2]);
                    string level = p[3];
                    int activeCourses = int.Parse(p[4]);
                    result.Add(new CourseAdministrator(name, salary, level, activeCourses));
                }
            }
            
            return result;
        }

        public static void SaveEmployeesToTextFile(List<EmployeeBase> emplist, string path)
        {
            
            const char sep = '|';

            using var sw = new StreamWriter(path, append:false);  

            for (int i = 0; i < emplist.Count; i++)
            {
                var e = emplist[i];

                if (e is Teacher t)
                {   
                    sw.WriteLine($"Teacher{sep}{t.Name}{sep}{t.BaseSalary}{sep}{t.EmployeeLevel}{sep}{t.Subject}{sep}{t.ClassesPerWeek}");
                }
                else if(e is Administrator a)
                {
                    sw.WriteLine($"Administrator{sep}{a.Name}{sep}{a.BaseSalary}{sep}{a.EmployeeLevel}{sep}{a.Department}");
                }
                else if (e is CourseAdministrator ca)
                {
                    sw.WriteLine($"CourseAdministrator{sep}{ca.Name}{sep}{ca.BaseSalary}{sep}{ca.EmployeeLevel}{sep}{ca.ActiveCourses}");
                }
            }


        }

        public static void SortEmployees(List<EmployeeBase> emplist)
        {
            Console.WriteLine("Would you like to sort employees by \n(1): Name (2):Salary");
            int c = int.Parse(Console.ReadLine());
            
            switch (c)
            {
                case 1:
                    
                    emplist = emplist.OrderBy(e => e.Name).ToList(); //OrderBy for name order with start of A
                    foreach (EmployeeBase e in emplist)
                    {
                        Console.WriteLine(e.ToString()); 
                    }

                    break;
                case 2:
                    emplist = emplist.OrderByDescending(e => e.BaseSalary).ToList(); //OrderByDecending for highest number first
                    foreach (EmployeeBase e in emplist)
                    {
                        Console.WriteLine(e.ToString()); 
                    }
                    break;
            }
        }

        public static void ChangeBaseSalary(List<EmployeeBase> allEmplyees)
        {
            EmployeeBase emp = null;
            Console.WriteLine("Chose an employee to change base salary." );
            for(int i = 0; i < allEmplyees.Count; i++)
            {
                
                Console.WriteLine($"[{i+1}]: {allEmplyees[i].Name}");
            }
            int idx = int.Parse(Console.ReadLine());
            Console.Write("What is the new salary? ");
            int newsalary = int.Parse(Console.ReadLine());

            allEmplyees[idx - 1].ChangeSalary(newsalary);
            Console.WriteLine($"{allEmplyees[idx - 1].Name} New salary is {allEmplyees[idx - 1].BaseSalary}");
        }

        public static void RemoveEmplyeByName(List<EmployeeBase> allEmplyees)
        {
            Console.Write("Who would you like to remove?\nEnter Name: ");
            string name = Console.ReadLine();
            EmployeeBase emp = null;
            foreach(EmployeeBase e in allEmplyees)
            {
                if(e.Name == name)
                {
                    emp = e;
                }    
            }
            if (emp != null)
            {
                allEmplyees.Remove(emp);
                Console.WriteLine($"{emp.Name} has been removed");
            }
            else
            {
                Console.WriteLine("Emplyee not found.");
            }
        }

        public static EmployeeBase AddNewEmployee(List<EmployeeBase> allEmplyees)
        {
            Console.WriteLine("Add the name of Employee");
            string name = Console.ReadLine().Trim();
            Console.WriteLine("What is their salary");
            int salary = int.Parse(Console.ReadLine());

            string level = "";
            while (true)
            {
                Console.WriteLine("Are they a (1):Senior or (2): Regular employee ");
                int choice = int.Parse(Console.ReadLine());
                if (choice == 1)
                {
                    level = "Senior";
                    break;
                }
                if (choice == 2)
                {
                    level = "Regular";
                    break;
                }
                Console.WriteLine("Invalid choice");
            }
            Console.WriteLine("what position do they have?\n(1): Teacher \n(2): Administrator \n(3): Course Administrator");
            
            int c = int.Parse(Console.ReadLine());
            switch (c)
            {
                case 1:
                    Console.WriteLine("What subject are they teching? ");
                    string subject = Console.ReadLine();
                    Console.WriteLine("How many classes per week do they teach? ");
                    int classesPerWeek = int.Parse(Console.ReadLine());

                    Teacher newTeacher = new(name, salary, level, subject, classesPerWeek);
                    allEmplyees.Add(newTeacher);
                    return newTeacher;
                    break;
                case 2:
                    Console.WriteLine("What Department are they handeling? ");
                    string department = Console.ReadLine();
                    Administrator newadmin = new(name, salary, level, department);
                    allEmplyees.Add(newadmin);
                    return newadmin;
                    break;
                case 3:
                    Console.WriteLine("How many active courses do they have?");
                    int activeCourses = int.Parse(Console.ReadLine());
                    CourseAdministrator newCourseAdmin = new(name, salary, level, activeCourses);
                    allEmplyees.Add(newCourseAdmin);
                    return newCourseAdmin;
                    break;
            }
            return null;

        }

        static void GetTotalGrossSalary(List<EmployeeBase> allEmplyees, out double sum)
        {
            sum = 0;
            foreach(EmployeeBase emp in allEmplyees)
            {
                if(emp.EmployeeLevel == "Senior")
                {
                    sum += emp.BaseSalary;
                    sum += 5000;
                }
                else
                {
                    sum += emp.BaseSalary;
                }
            }
            Console.WriteLine($"Total GROSS salaries amount for all emplyees: {sum}");
        }
        static void GetTotalNetSalary(List<EmployeeBase> allEmplyees, out double sum)
        {
            sum = 0;
            foreach(EmployeeBase emp in allEmplyees)
            {
                double amount = SalaryCalculator.CalculateTotalSalarySum(emp.EmployeeLevel,emp.BaseSalary);
                sum += amount;
            }
            Console.WriteLine($"Total amount of NET salary for emplyees: {sum}");

        }


        static void CalculateTaxesForAllEmployees(List<EmployeeBase> allEmplyees)
        {
            double gross;
            GetTotalGrossSalary(allEmplyees, out gross);
            double net;
            GetTotalNetSalary(allEmplyees, out net);

            double sum = gross - net; 
            Console.WriteLine($"Total amount of taxes to pay for all emplyees: {sum} ");

        }


    }
}
