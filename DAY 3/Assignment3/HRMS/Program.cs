using EmployeeLib;

class Program
{
    static void Main()
    {
        Employee emp = null;

        while (true)
        {
            Console.WriteLine("\n--- HRMS MENU ---");
            Console.WriteLine("1. Create Manager");
            Console.WriteLine("2. Create Supervisor");
            Console.WriteLine("3. Create Wage Employee");
            Console.WriteLine("4. Print Employee");
            Console.WriteLine("0. Exit");

            Console.Write("Enter choice: ");
            int ch = int.Parse(Console.ReadLine());

            switch (ch)
            {
                case 1: emp = new Manager(); emp.Accept(); break;
                case 2: emp = new Supervisor(); emp.Accept(); break;
                case 3: emp = new WageEmp(); emp.Accept(); break;
                case 4:
                    if (emp != null) emp.Print();
                    else Console.WriteLine("No employee created.");
                    break;
                case 0: return;
            }
        }
    }
}
