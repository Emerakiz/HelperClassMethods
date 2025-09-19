namespace HelperClassMethods
{
    internal class Program
    {
        static void Main(string[] args)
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
                    Console.ForegroundColor= ConsoleColor.Gray;
                    break;
                default:
                    Console.WriteLine("No its not.");
                    break;
            }

            Console.WriteLine($"Welcome {name}!");
        }
    }
}
