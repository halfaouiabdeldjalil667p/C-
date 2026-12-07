using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the first number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter the second number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter an operation (+, -, *, /): ");
        string op = Console.ReadLine();

        if (op == "+")
        {
            Console.WriteLine("Result: " + (a + b));
        }
        else if (op == "-")
        {
            Console.WriteLine("Result: " + (a - b));
        }
        else if (op == "*")
        {
            Console.WriteLine("Result: " + (a * b));
        }
        else if (op == "/")
        {
            if (b == 0)
            {
                Console.WriteLine("Error: division by zero is not allowed.");
            }
            else
            {
                Console.WriteLine("Result: " + (a / b));
            }
        }
        else
        {
            Console.WriteLine("Error: unknown operation.");
        }
    }
}