using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Question3
{

    class Employee
    {
        // Private fields (data hiding)
        private int id;
        private string name;
        private double salary;

        // Public properties (controlled access)
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value > 0) // validation
                    salary = value;
                else
                    Console.WriteLine("Salary must be positive");
            }
        }
    }

    internal class Question3
    {
        static void Main(string[] args)
        {

            // Create object of Employee
            Employee emp = new Employee();

            // Set values using properties
            emp.Id = 1;
            emp.Name = "Geeta";
            emp.Salary = 50000;

            // Display values
            Console.WriteLine("Employee Details:");
            Console.WriteLine("Id: " + emp.Id);
            Console.WriteLine("Name: " + emp.Name);
            Console.WriteLine("Salary: " + emp.Salary);

            // Pause console
            Console.ReadKey();
        }
    }
}
