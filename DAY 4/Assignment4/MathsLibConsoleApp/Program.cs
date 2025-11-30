using System.Reflection;

class Program
{
    static void Main()
    {
        Assembly asm = Assembly.LoadFrom("MathsLib.dll");
        Type t = asm.GetType("MathsLib.Maths");
        object obj = Activator.CreateInstance(t);

        while (true)
        {
            Console.WriteLine("\n--- Reflection Calculator ---");
            Console.WriteLine("1. Sum");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Multiply");
            Console.WriteLine("4. Divide");
            Console.WriteLine("0. Exit");

            Console.Write("Enter choice: ");
            int ch = int.Parse(Console.ReadLine());
            if (ch == 0) break;

            Console.Write("Enter A: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter B: ");
            int b = int.Parse(Console.ReadLine());

            string method = ch switch
            {
                1 => "Sum",
                2 => "Subtract",
                3 => "Multiply",
                4 => "Divide",
                _ => ""
            };

            MethodInfo mi = t.GetMethod(method);
            int result = (int)mi.Invoke(obj, new object[] { a, b });

            Console.WriteLine($"Result = {result}");
        }
    }
}
