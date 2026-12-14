using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp.Fundamentals
{
    public class Employee 
    {
        private readonly int employeeId;
        private string employeeName;
        private bool isActive;
        private string department;
        private decimal salary;

        public Employee(int employeeId, string emplpoyeeName, bool isActive, string department, decimal salary)
        {
            this.employeeId = employeeId;
            this.employeeName = emplpoyeeName;
            this.isActive = isActive;
            this.department = department;
            this.salary = salary;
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
