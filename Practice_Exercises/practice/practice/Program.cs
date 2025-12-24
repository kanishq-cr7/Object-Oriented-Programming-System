using static System.Console;
namespace exam2
{
    internal class Program
    {
        static void Main()
        {
            introductionMethod();
            int height;
            int width;
            userInputs(out height, out width);
            double area = computeMethod(height, width);
            displayMethod(height, width, area);

        }
        public static void introductionMethod()
        {
            Console.WriteLine("This program is to used ");
        }
        public static void userInputs(out int height, out int width)
        {
            do
            {
                WriteLine("Enter the height");
                height = Convert.ToInt32(Console.ReadLine());
            } while (height <= 0);
            do
            {
                WriteLine("Enter the width");
                width = Convert.ToInt32(Console.ReadLine());
            } while (width <= 0);
        }
        public static double computeMethod(int height, int width)
        {
            float area;
            area = (height * width) / 2;
            return area;
        }
        public static void displayMethod(int height, int width, double area)
        {
            WriteLine(" Height is {0}. Width is {1}. Area is {2}", height, width, area.ToString("F2"));
        }
    }
}

