namespace EmployeeLib;

public enum DepartmentType { HR, Development, Testing, Admin }

public class Employee : Person
{
    private static int count = 1;
    public int Id { get; }
    public double Salary { get; set; }
    public string Designation { get; set; }
    public DepartmentType Dept { get; set; }

    public Employee()
    {
        Id = count++;
    }

    public Employee(double salary, string designation, DepartmentType dept)
    {
        Id = count++;
        Salary = salary;
        Designation = designation;
        Dept = dept;
    }

    public override void Accept()
    {
        base.Accept();

        Console.Write("Enter Salary: ");
        Salary = double.Parse(Console.ReadLine());

        Console.Write("Enter Designation: ");
        Designation = Console.ReadLine();

        Console.Write("Enter Department (0=HR,1=Dev,2=Testing,3=Admin): ");
        Dept = (DepartmentType)int.Parse(Console.ReadLine());
    }

    public override void Print()
    {
        Console.WriteLine(ToString());
    }

    public override string ToString()
    {
        return $"ID: {Id}, {base.ToString()}, Salary: {Salary}, Designation: {Designation}, Dept: {Dept}";
    }
}
