namespace EmployeeLib;

public class Date
{
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public Date() { }

    public Date(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

    public void AcceptDate()
    {
        Console.Write("Enter Day: ");
        Day = int.Parse(Console.ReadLine());

        Console.Write("Enter Month: ");
        Month = int.Parse(Console.ReadLine());

        Console.Write("Enter Year: ");
        Year = int.Parse(Console.ReadLine());
    }

    public void PrintDate()
    {
        Console.WriteLine(ToString());
    }

    public bool IsValid()
    {
        return DateTime.TryParse($"{Year}-{Month}-{Day}", out _);
    }

    public override string ToString()
    {
        return $"{Day}/{Month}/{Year}";
    }

    // Static method for age calculation
    public static int CalculateAge(Date dob)
    {
        DateTime birth = new(dob.Year, dob.Month, dob.Day);
        int age = DateTime.Now.Year - birth.Year;
        if (DateTime.Now.DayOfYear < birth.DayOfYear) age--;
        return age;
    }
}
