namespace EmployeeLib;

public class Manager : Employee
{
    public double Bonus { get; set; }

    public Manager()
    {
        Designation = "Manager";
    }

    public override void Accept()
    {
        base.Accept();
        Designation = "Manager";

        Console.Write("Enter Bonus: ");
        Bonus = double.Parse(Console.ReadLine());
    }

    public override string ToString()
    {
        return base.ToString() + $", Bonus: {Bonus}";
    }
}
