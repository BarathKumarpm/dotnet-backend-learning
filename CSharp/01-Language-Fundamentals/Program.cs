using System.Linq;
using CSharp.Fundamentals;

namespace CSharp.Fundamentals;

public class Program 
{
    public static void Main(string[] args) 
    {
        Employee emp1 = new Employee(
            employeeId: 1200,
            emplpoyeeName: "Aston",
            isActive: true,
            department: "Engineering",
            salary: 85000.0m
            );

        Employee emp2 = new Employee(
            employeeId: 1400,
            emplpoyeeName: "Martin",
            isActive: true,
            department: "Sales",
            salary: 96000.0m
            );

        emp1.PrintDetails();
        emp2.PrintDetails();
    }
}