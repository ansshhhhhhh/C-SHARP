namespace EmployeeLib;

public class Person
{
    public string Name { get; set; }
    public bool Gender { get; set; }   // true = male, false = female
    public Date Birth { get; set; }
    public string Address { get; set; }

    public int Age => Date.CalculateAge(Birth);

    public Person()
    {
        Birth = new Date();
    }

    public Person(string name, bool gender, Date birth, string address)
    {
        Name = name;
        Gender = gender;
        Birth = birth;
        Address = address;
    }

    public virtual void Accept()
    {
        Console.Write("Enter Name: ");
        Name = Console.ReadLine();

        Console.Write("Gender (1=Male, 0=Female): ");
        Gender = Console.ReadLine() == "1";

        Console.WriteLine("Enter Birth Date:");
        Birth = new Date();
        Birth.AcceptDate();

        Console.Write("Enter Address: ");
        Address = Console.ReadLine();
    }

    public virtual void Print()
    {
        Console.WriteLine(ToString());
    }

    public override string ToString()
    {
        return $"Name: {Name}, Gender: {(Gender ? "Male" : "Female")}, Birth: {Birth}, Age: {Age}, Address: {Address}";
    }
}

