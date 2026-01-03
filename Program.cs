using System;
using System.Collections.Generic;
using System.Linq; // Needed for lambda methods like Where()

namespace LambdaExpressionAssignment
{
    // Employee class with required properties
    class Employee
    {
        public int Id { get; set; }

        // first name
        public string FirstName { get; set; }

        //last name
        public string LastName { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // the list of 10 employees
            List<Employee> employees = new List<Employee>()
            {
                new Employee { Id = 1, FirstName = "Joe",  LastName = "Smith" },
                new Employee { Id = 2, FirstName = "Joe",  LastName = "Mama" },
                new Employee { Id = 3, FirstName = "Sam", LastName = "Jones" },
                new Employee { Id = 4, FirstName = "Sanrick", LastName = "Stone" },
                new Employee { Id = 5, FirstName = "Sandy", LastName = "Taylor" },
                new Employee { Id = 6, FirstName = "Sammy", LastName = "Billy" },
                new Employee { Id = 7, FirstName = "Sandra", LastName = "Gonzales" },
                new Employee { Id = 8, FirstName = "Sanson", LastName = "Zepeda" },
                new Employee { Id = 9, FirstName = "Xayah",  LastName = "Hernandez" },
                new Employee { Id = 10, FirstName = "Gwen", LastName = "Rojas" }
            };

            // Create a new list of employees with first name "Joe"

            // This list will hold employees named jo
            List<Employee> joeEmployeesForeach = new List<Employee>();

            // Loop through each employee in the employees list
            foreach (Employee employee in employees)
            {
                // Check the FirstName property of the current employee
                if (employee.FirstName == "Joe")
                {
                    // If the first name is Joe add that employee to the Joe list
                    joeEmployeesForeach.Add(employee);
                }
            }

            // Display results from foreach version
            Console.WriteLine("Employees named Joe (FOREACH):");
            foreach (Employee joe in joeEmployeesForeach)
            {
                Console.WriteLine($"{joe.Id}: {joe.FirstName} {joe.LastName}");
            }

            Console.WriteLine();

            // Do the same thing using a lambda expression

            // Where() filters the list, ToList() turns it into a new List<Employee>
            List<Employee> joeEmployeesLambda = employees
                .Where(e => e.FirstName == "Joe")
                .ToList();

            Console.WriteLine("Employees named Joe (LAMBDA):");
            foreach (Employee joe in joeEmployeesLambda)
            {
                Console.WriteLine($"{joe.Id}: {joe.FirstName} {joe.LastName}");
            }

            Console.WriteLine();

            // Make a list of all employees with an Id number greater than 5

            // Filter employees where Id is greater than 5
            List<Employee> idGreaterThanFive = employees
                .Where(e => e.Id > 5)
                .ToList();

            Console.WriteLine("Employees with Id > 5 (LAMBDA):");
            foreach (Employee emp in idGreaterThanFive)
            {
                Console.WriteLine($"{emp.Id}: {emp.FirstName} {emp.LastName}");
            }

            Console.WriteLine("\npress enter to exit");
            Console.ReadLine();
        }
    }
}
