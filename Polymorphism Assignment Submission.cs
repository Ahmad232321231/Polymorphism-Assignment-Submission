using System;

namespace PolymorphismAssignment
{
    // Define an interface called IQuittable
    public interface IQuittable
    {
        // Any class that implements this interface must define this method
        void Quit();
    }

    // Define an Employee class that inherits from IQuittable
    public class Employee : IQuittable
    {
        // Auto-implemented properties for Employee details
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Implement the Quit() method from IQuittable
        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} has quit the company.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an Employee object and set its properties
            Employee employee = new Employee() { Id = 1, FirstName = "Alice", LastName = "Johnson" };

            // Use polymorphism: treat the Employee object as an IQuittable object
