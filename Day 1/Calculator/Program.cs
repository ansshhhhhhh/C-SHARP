namespace Calculator
{
    internal class Program
    {
         

        static void Main(string[] args)
        {
            string op;
            double result;

            Console.WriteLine("Enter First Number");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter Second Number");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("----Calculator---");
            Console.WriteLine("1)+");
            Console.WriteLine("2)-");
            Console.WriteLine("3)*");
            Console.WriteLine("4)/");

            op = Console.ReadLine();

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    Console.WriteLine($"{num1} + {num2} = {result}");
                    break;

                case "-":

                    result = num1 - num2;
                    Console.WriteLine($"{num1} - {num2} = {result}");
                    break;

                case "*":

                    result = num1 * num2;
                    Console.WriteLine($"{num1} * {num2} ={result}");
                    break;

                case "/":

                    result = num1 / num2;
                    Console.WriteLine($"{num1} / {num2} = {result}");
                    break;

                default:

                    Console.WriteLine("Invalid Operation");
                    break;


             }
            Console.ReadKey();
        }
    }
}
