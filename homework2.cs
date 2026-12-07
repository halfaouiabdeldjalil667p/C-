using System;

class Program
{
    static void Main()
    {
        Console.Write("Convert from (C) Celsius or (F) Fahrenheit? ");
        string choice = Console.ReadLine().Trim().ToUpper();

        Console.Write("Enter the temperature: ");
        double temp = double.Parse(Console.ReadLine());

        if (choice == "C")
        {
            double f = temp * 1.8 + 32;
            Console.WriteLine(temp + "°C = " + f + "°F");
        }
        else if (choice == "F")
        {
            double c = (temp - 32) / 1.8;
            Console.WriteLine(temp + "°F = " + c + "°C");
        }
        else
        {
            Console.WriteLine("Error: please enter C or F.");
        }
    }
}