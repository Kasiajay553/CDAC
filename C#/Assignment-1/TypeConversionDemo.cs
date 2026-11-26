using System;

namespace TypeConversionDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int wholeNumber = 42;
            double autoDouble = wholeNumber;
            Console.WriteLine("1. Implicit (int -> double): " + autoDouble);

           double decimalValue = 98.76;
            int castInt = (int)decimalValue; 
            Console.WriteLine("2. Explicit Cast (double -> int): " + castInt);

            
            string ageText = "25";
            int age = Convert.ToInt32(ageText); 
            Console.WriteLine("3. Convert.ToInt32 (string -> int): " + (age + 5)); 

            
            string priceText = "199.99";
            double price = double.Parse(priceText); 
            Console.WriteLine("4. double.Parse (string -> double): " + price);

            
            string invalidInput = "Hello123";
            bool success = int.TryParse(invalidInput, out int safeNumber);
            Console.WriteLine($"5. int.TryParse ('{invalidInput}'): Success = {success}, Value = {safeNumber}");

        
            int score = 100;
            bool isPassed = true;
            string scoreText = score.ToString();
            string statusText = isPassed.ToString();
            Console.WriteLine($"6. .ToString(): Score is '{scoreText}' and Status is '{statusText}'");

           
            char letter = 'A';
            int asciiValue = letter; 
            char backToChar = (char)(asciiValue + 1); 
            Console.WriteLine($"7. Char <-> Int: '{letter}' = {asciiValue}, Next letter = '{backToChar}'");
        }
    }
}
