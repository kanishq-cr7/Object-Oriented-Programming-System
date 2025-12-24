using static System.Console;
using System;
namespace MinValue
{
    internal class Program
    {
        static void Main()
        {
            introductionMethod();
            double a, b, c;
            userInputs(out a, out b, out c);
            double minvalue = computeMethod(a, b, c);
            displayMethod(a, b, c, minvalue);
        }
        public static void introductionMethod()
        {
            WriteLine("This program is used to identify the minimum value of the three double values");
            WriteLine();
            WriteLine("You will be asked to enter the three values");
            WriteLine();
        }
        public static void userInputs(out double a, out double b, out double c)
        {
            do
            {
                WriteLine("Enter the value of a");
                a = Convert.ToDouble(Console.ReadLine());
            } while (a > 10);
            do
            {
                WriteLine("Enter the value of b");
                b = Convert.ToDouble(Console.ReadLine());
            } while (b > 10);
            do
            {
                WriteLine("Enter the value of c");
                a = Convert.ToDouble(Console.ReadLine());
            } while (c > 10);
        }
        public static double computeMethod(double a, double b, double c)
        {
           
            return Math.Min(Math.Min(a, b), c);
        }
        public static void displayMethod(double a, double b, double c, double minvalue)
        {
            WriteLine(" the value of a is {0}, b is {1}, and c is {2}. The minimum value is {3}", a.ToString("F2"), b.ToString("F2"), c.ToString("F2"), minvalue.ToString("F2"));
    }
}