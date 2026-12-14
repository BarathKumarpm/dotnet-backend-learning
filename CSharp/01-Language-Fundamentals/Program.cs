using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using CSharp.Fundamentals;

namespace CSharp.Fundamentals;

public class Program 
{
    public static void Main(string[] args) 
    {
        Console.OutputEncoding = Encoding.UTF8;
        var enIn = new CultureInfo("en-IN");

        // 1. Create employee objects
        Employee emp1 = new Employee(
            employeeId: 1200,
            employeeName: "Aston",
            employeeAge: 30,
            isActive: true,
            department: "Engineering",
            salary: 85000m
        );

        Employee emp2 = new Employee(
            employeeId: 1400,
            employeeName: "Gary",
            employeeAge: 27,
            isActive: true,
            department: "Sales",
            salary: 96000m
        );

        Employee emp3 = new Employee(
            employeeId: 1600,
            employeeName: "Sarah Miller",
            employeeAge: 24,
            isActive: true,
            department: "Finance",
            salary: 75000m
        );

        // 2. Display individual employee details
        Console.WriteLine("--- Initial Employee Details ---");

        emp1.PrintDetails();
        emp2.PrintDetails();
        emp3.PrintDetails();

        // 3. Modify employee information through methods
        emp1.UpdateName("Aston Martin");
        emp2.UpdateName("Gary Cooper");

        emp2.TransferDepartment("Marketing");

        // 4. Deactivate an employee
        emp2.DeactivateEmployee();

        // 5. Update salary with exception handling
        try
        {
            emp1.UpdateSalary(90000m);
            Console.WriteLine("\nSalary updated successfully.");
        } 
        catch (ArgumentOutOfRangeException ex) 
        {
            Console.WriteLine($"Salary update failed: {ex.Message}");
        }

        // 6. Demonstrate invalid input
        try
        {
            emp1.UpdateSalary(-5000m);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Invalid salary rejected: {ex.Message}");
        }

        // 7. Store objects in a collection
        List<Employee> empList = new List<Employee>
        {
            emp1,
            emp2,
            emp3
        };

        // 8. Display all employees
        Console.WriteLine("\n--- Updated Employee Details ---");

        foreach (Employee employee in empList) 
        {
            employee.PrintDetails();
        }

        // 9. Filter active employees using LINQ
        var activeEmployees = empList
            .Where(emp => emp.IsActive == true)
            .ToList();

        Console.WriteLine("\n--- Active Employees ---");

        foreach (Employee employee in activeEmployees) 
        {
            Console.WriteLine($"{employee.EmployeeName} - {employee.Department}");
        }

        // 10. Calculate average salary of active employees
        decimal avgSalary = activeEmployees
            .Average(emp => emp.AnnualSalary);

        Console.WriteLine($"\nAverage Active Employee Salary: {avgSalary.ToString("C", enIn)}");

        // 11. Access computed property
        Console.WriteLine($"Aston's Annual Salary: {emp1.AnnualSalary.ToString("C", enIn)}");

        // 12. Access static property
        Console.WriteLine($"Total Employees Created: {Employee.TotalCreated}");
    }
}