using System;

class Program
{
    static void Main()
    {
        // Show instructions
        ShowInstructions();

        // Declare variables
        double value1, value2, value3;
        GetInputValues(out value1, out value2, out value3);

        // Compute minimum value
        double minValue = FindMinimum(value1, value2, value3);

        // Display output
        DisplayOutput(minValue);
    }

    static void ShowInstructions()
    {
        Console.WriteLine("This program finds the minimum value among three given double values.");
        Console.WriteLine("Please enter three double values when prompted.");
        Console.WriteLine();
    }

    static void GetInputValues(out double value1, out double value2, out double value3)
    {
        Console.Write("Enter the first double value: ");
        value1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the second double value: ");
        value2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter the third double value: ");
        value3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine();
    }

    static double FindMinimum(double a, double b, double c)
    {
        return Math.Min(Math.Min(a, b), c);
    }

    static void DisplayOutput(double minValue)
    {
        Console.WriteLine($"The minimum value among the three given values is: {minValue:F2}");
    }
}