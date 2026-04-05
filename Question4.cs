using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question4
{
    class Employee
    {
        public int Id;
        public string Name;
        public double Salary;
    }
    internal class Question4
    {
        static void Main(string[] args)
        {
            // Create list of employees
            List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Ram", Salary = 40000 },
            new Employee { Id = 2, Name = "Shyam", Salary = 60000 },
            new Employee { Id = 3, Name = "Kumar", Salary = 75000 },
            new Employee { Id = 4, Name = "Seeta", Salary = 30000 }
        };

            // LINQ query to filter salary > 50000
            var result = employees.Where(e => e.Salary > 50000);

            // Display filtered employees
            Console.WriteLine("Employees with Salary > 50000:");
            foreach (var emp in result)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }

            // Pause console
            Console.ReadKey();
        }
    }
}
