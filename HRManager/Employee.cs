// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Course: .NET C#
// File: Employee.cs
// Assignment: Inheritance Demo
// Date: June 2026
//
// About this class:
// This class represents a basic employee and demonstrates
// a virtual property that can be overridden by a child class.
// =======================================================

namespace HRManager
{
    public class Employee
    {
        public int EmpNum { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public virtual string PaySummary
        {
            get
            {
                return "No pay for base class employee.";
            }
        }

        public override string ToString()
        {
            return EmpNum + " " + FirstName + " " + LastName;
        }
    }
}