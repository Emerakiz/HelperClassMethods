using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelperClassMethods
{
    public static class Helper
    {
        // CONSOLE
        //1
        public static void FavoriteColor()
        {
            Console.WriteLine("What is your name?");
            string name = Console.ReadLine();

            Console.WriteLine("What is your favorite color?");
            string color = Console.ReadLine().ToLower();


            switch (color)
            {
                case "red":
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case "blue":
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case "green":
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case "yellow":
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case "pink":
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case "purple":
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    break;
                case "black":
                    Console.ForegroundColor = ConsoleColor.Black;
                    break;
                case "white":
                    break;
                case "brown":
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    break;
                case "gray":
                    Console.ForegroundColor = ConsoleColor.Gray;
                    break;
                default:
                    Console.WriteLine("No its not.");
                    break;
            }

            Console.WriteLine($"Welcome {name}!");
            Console.ResetColor();
        }

        //2
        public static void SumAdd()
        {
            Console.Write("Enter a number: ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Enter another number: ");
            int y = int.Parse(Console.ReadLine());

            int sum = x + y;

            Console.WriteLine($"Sum is: {sum}");
        }

        //3
        public static void Writing()
        {
            Console.WriteLine("Write anything. Exit by writing 'Exit'");

            while (true)
            {
                string input = Console.ReadLine().ToLower();
                if (input == "exit")
                {
                    break;
                }
            }
        }

        // MATH
        //1
        public static void SquareRoot()

        {
            Console.Write("Enter a number to get its square root: ");
            double x = double.Parse(Console.ReadLine());

            x = Math.Sqrt(x);

            Console.WriteLine(x);
        }

        //2
        public static void MinNumb()
        {
            Console.Write("Enter a number: ");
            int x = int.Parse(Console.ReadLine());

            Console.Write("Enter a number: ");
            int y = int.Parse(Console.ReadLine());

            int min = Math.Min(x, y);

            Console.WriteLine($"The smallest number is {min}");
        }

        //3
        public static void AreaCircle()
        {
            Console.WriteLine("Area of a circle");
            Console.Write("Enter radius: ");
            double r = double.Parse(Console.ReadLine());

            double a = Math.PI * Math.Pow(r, 2);

            double ar = Math.Ceiling(a * 100) / 100;

            
            Console.WriteLine($"Area = {ar}");
        }
    }
}
