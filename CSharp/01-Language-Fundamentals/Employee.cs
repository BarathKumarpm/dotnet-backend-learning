using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp.Fundamentals
{
    public class Employee 
    {
        private readonly int _employeeId;
        private string _employeeName;
        private bool _isActive;
        private string _department;
        private decimal _salary;

        public Employee(int employeeId, string emplpoyeeName, bool isActive, string department, decimal salary)
        {
            this._employeeId = employeeId;
            this._employeeName = emplpoyeeName;
            this._isActive = isActive;
            this._department = department;
            this._salary = salary;
        }

        public void PrintDetails() 
        {
            Console.WriteLine($"""
            The Employee's Id {employeeId},
            The Employee's Name {employeeName},
            The Employee work status is {isActive},
            The Employee work department is {department}
            The Employee's Salary is {salary}
        """);
        }
    }
}
