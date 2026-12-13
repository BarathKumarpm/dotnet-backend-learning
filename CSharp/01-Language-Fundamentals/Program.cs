using System.Linq;

namespace CSharp.Fundamentals;

public class Program 
{
    public static void Main(string[] args) 
    {
        int employeeId = 1200;
        string employeName = "Aston";
        bool isActive = true;
        var department = "Engineering";

        dynamic value = 80000;
        value = "Eigthy Thousand Dollars only";

        Console.WriteLine($"""
            The Employee's Id {employeeId},
            The Employee's Name {employeName},
            The Employee work status is {isActive},
            The Employee work department is {department}
            The Employee's Salary is {value}
        """);
    }
}