using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the number of grades: ");
        int n = int.Parse(Console.ReadLine());

        double sum = 0;

        for (int i = 1; i <= n; i++)
        {
            Console.Write("Enter grade " + i + ": ");
            double grade = double.Parse(Console.ReadLine());
            sum += grade;
        }

        double average = sum / n;
        Console.WriteLine("Average: " + average.ToString("F2"));

        if (average >= 3.0)
        {
            Console.WriteLine("The student passed.");
        }
        else
        {
            Console.WriteLine("The student did not pass.");
        }
    }
}