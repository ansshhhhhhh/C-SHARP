namespace EmployeeLib;

public class Supervisor : Employee
{
    public int Subordinates { get; set; }

    public Supervisor()
    {
        Designation = "Supervisor";
    }

    public override void Accept()
    {
        base.Accept();
        Designation = "Supervisor";

        Console.Write("Enter Number of Subordinates: ");
        Subordinates = int.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return base.ToString() + $", Subordinates: {Subordinates}";
    }
}
