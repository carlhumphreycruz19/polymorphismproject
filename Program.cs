using System;

namespace EmployeeApp
{
    // Define an interface called IQuittable
    // Interfaces only specify method signatures, not implementations.
    interface IQuittable
    {
        // The Quit() method must be implemented by any class that inherits this interface.
        void Quit();
    }

    // Define an Employee class
    // This class will inherit from the IQuittable interface
    class Employee : IQuittable
    {
        // Add a property to give the employee a name (for demonstration purposes).
        public string Name { get; set; }

        // Constructor to set employee name when creating an object.
        public Employee(string name)
        {
            Name = name;
        }

        // Implement the Quit() method from the IQuittable interface.
        // Here, we simply print a message that the employee has quit.
        public void Quit()
        {
            Console.WriteLine($"{Name} has quit the company. Wishing them the best!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an Employee object with a name.
            Employee emp = new Employee("John Doe");

            // Use polymorphism: an object of type IQuittable can hold a reference
            // to any object that implements the IQuittable interface.
            IQuittable quittableEmp = emp;

            // Call the Quit() method on the IQuittable reference.
            quittableEmp.Quit();

            // Keep console window open until a key is pressed.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

