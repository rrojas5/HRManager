// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Course: .NET C#
// File: HourlyEmployee.cs
// Assignment: Inheritance Demo
// Date: June 2026
//
// About this class:
// This class inherits from Employee and overrides the
// PaySummary property and ToString method.
// =======================================================

namespace HRManager
{
    public class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; set; }

        public HourlyEmployee() : base()
        {
            HourlyRate = 15.0M;
        }

        public override string PaySummary
        {
            get
            {
                return "This employee is payed " + HourlyRate + " per hour";
            }
        }

        public override string ToString()
        {
            return base.ToString() + " Hourly Employee";
        }
    }
}