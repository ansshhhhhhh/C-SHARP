namespace EmployeeLib;

public class WageEmp : Employee
{
    public int Hours { get; set; }
    public int Rate { get; set; }

    public WageEmp()
    {
        Designation = "Wage";
    }

    public override void Accept()
    {
        base.Accept();
        Designation = "Wage";

        Console.Write("Enter Hours: ");
        Hours = int.Parse(Console.ReadLine());

        Console.Write("Enter Rate per Hour: ");
        Rate = int.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return base.ToString() + $", Hours: {Hours}, Rate: {Rate}";
    }
}
