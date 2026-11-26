using System;
namespace Question6
{
    using System;

class ParameterDemo
{
   
    static void Increment(ref int number)
    {
        number += 1;
    }

    
    static void Calculate(int a, int b, out int sum, out int difference)
    {
        sum = a + b;
        difference = a - b;
    }

    
    static void Display(in int number)
    {
        
        Console.WriteLine($"Value inside Display (in): {number}");
    }

    
    static int CalculateTotal(params int[] numbers)
    {
        int total = 0;
        foreach (int num in numbers)
        {
            total += num;
        }
        return total;
    }

  
    static void Main()
    {
        
        int myNum = 10;
        Console.WriteLine($"Before Increment: {myNum}");
        Increment(ref myNum);
        Console.WriteLine($"After Increment (ref): {myNum}\n");

        
        int num1 = 25, num2 = 15;
        Calculate(num1, num2, out int sumResult, out int diffResult);
        Console.WriteLine($"Calculate (out) for {num1} and {num2} -> Sum: {sumResult}, Difference: {diffResult}\n");

        
        int readOnlyNum = 50;
        Display(in readOnlyNum);
        Console.WriteLine();

        
        int total1 = CalculateTotal(5, 10, 15);
        int total2 = CalculateTotal(1, 2, 3, 4, 5, 6);
        Console.WriteLine($"CalculateTotal (params) with 3 args: {total1}");
        Console.WriteLine($"CalculateTotal (params) with 6 args: {total2}");
    }
}

}