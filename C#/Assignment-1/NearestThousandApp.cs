using System;

namespace NearestThousandApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter an integer number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            
            int nearestThousand = (int)(Math.Round(number / 1000.0, MidpointRounding.AwayFromZero) * 1000);

            Console.WriteLine("Nearest thousand of " + number + " is: " + nearestThousand);
        }
    }
}
