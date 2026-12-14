using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace CSharp.Fundamentals
{
    public class Employee 
    {
        private static int _totalCreated;
        private static readonly CultureInfo IndianCulture = new CultureInfo("en-In");

        public int EmployeeId { get; }
        public string EmployeeName { get; set; }
        public int EmployeeAge { get; set; } = 0;
        public bool IsActive { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }

        public static int TotalCreated => _totalCreated;

        public decimal AnnualSalary => Salary * 12;

        public Employee(int employeeId, string employeeName, int employeeAge, bool isActive, string department, decimal salary) 
        {
            if (employeeId <= 0) 
            {
                throw new ArgumentOutOfRangeException(nameof(employeeId));
            }
            if (employeeAge < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(employeeAge));
            }
            if (string.IsNullOrWhiteSpace(employeeName)) 
            {
                throw new ArgumentException("Employee name is required.", nameof(employeeName));
            }
            if (string.IsNullOrWhiteSpace(department)) 
            {
                throw new ArgumentException("Department name is required.", nameof(department));
            }
            if(salary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(salary));
            }

            EmployeeId = employeeId;
            EmployeeName = employeeName;
            EmployeeAge = employeeAge;
            IsActive = isActive;
            Department = department;
            Salary = salary;

            _totalCreated++;
        }

        public void UpdateName(string newName) 
        {
            if (string.IsNullOrWhiteSpace(newName)) 
            {
                throw new ArgumentException("Name cannot be empty.");
            }

            EmployeeName = newName.Trim();
        }

        public void TransferDepartment(string newDepartment) 
        {
            if (string.IsNullOrWhiteSpace(newDepartment)) 
            {
                throw new ArgumentException("Department name cannot be empty.", nameof(newDepartment));
            }

            Department = newDepartment.Trim();
        }

        public void UpdateSalary(decimal newSalary) 
        {
            if (newSalary < 0) 
            {
                throw new ArgumentOutOfRangeException(nameof(newSalary));
            }

            Salary = newSalary;
        }

        public void GiveRaise(decimal percentage) 
        {
            if (percentage <= 0) 
            {
                throw new ArgumentOutOfRangeException(nameof(percentage));
            }

            decimal increment = Salary * (percentage / 100m);
            Salary += increment;
        }

        public void DeactivateEmployee() 
        {
            IsActive = false;
        }

        public void PrintDetails() 
        {
            Console.WriteLine(this);
        }

        public override string ToString()
        {
            string monthlySalaryFormatted = Salary.ToString("C", IndianCulture);
            string annualSalaryFormatted = Salary.ToString("C", IndianCulture);

            return $"""
                Employee ID: {EmployeeId}
                Employee Name: {EmployeeName}
                Active: {IsActive}
                Department: {Department}
                Monthly Salary: {monthlySalaryFormatted}
                Annual Salary: {annualSalaryFormatted}
                """;
        }

    }
}
