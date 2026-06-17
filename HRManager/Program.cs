// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Course: .NET C#
// File: Program.cs
// Assignment: Inheritance Demo
// Date: June 2026
//
// About this program:
// This program demonstrates inheritance, overriding,
// polymorphism, and virtual properties using an Employee
// base class and an HourlyEmployee child class.
// =======================================================

namespace HRManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            emp.EmpNum = 1;
            emp.FirstName = "Steve";
            emp.LastName = "Jobs";

            HourlyEmployee hourEmp = new HourlyEmployee();
            hourEmp.EmpNum = 2;
            hourEmp.FirstName = "Bill";
            hourEmp.LastName = "Gates";
            hourEmp.HourlyRate = 15.00M;

            Console.WriteLine("Employee object:");
            Console.WriteLine("emp.ToString: " + emp.ToString());
            Console.WriteLine("emp.PaySummary: " + emp.PaySummary);
            Console.WriteLine();

            Console.WriteLine("HourlyEmployee object:");
            Console.WriteLine("hourEmp.ToString: " + hourEmp.ToString());
            Console.WriteLine("hourEmp.PaySummary: " + hourEmp.PaySummary);
            Console.WriteLine();

            Employee emp2 = hourEmp;

            Console.WriteLine("Polymorphism example:");
            Console.WriteLine("emp2.GetType: " + emp2.GetType());
            Console.WriteLine("emp2.ToString: " + emp2.ToString());
            Console.WriteLine("emp2.PaySummary: " + emp2.PaySummary);
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}