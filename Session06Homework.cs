using System;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;

namespace MyProject 
{

    class Program
    {
        
        static void Main (string[] args)
        {

            // ==== Exercise 1 ====//
            
            for (int i = 1; i <= 10 ; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            for (int i = 10; i >= 1 ; i--)
            {
                Console.Write(i + " ");
            }

            // ==== Exercise 2 ====//

            Console.Write("Enter a number: ");
            int num=int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10 ; i++)
            {
                Console.WriteLine($"{num} x {i} = {num * i}"); 
            }

            // ==== Exercise 3 ====//

            for (int i = -10; i <= 10 ; i+=2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            // ==== Exercise 4 ====//

            Console.Write("Enter first number: ");
            int num1=int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int num2=int.Parse(Console.ReadLine());

            int start=Math.Min(num1, num2);
            int end=Math.Max(num1, num2);
            for (int i = start ; i <= end ; i++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            Console.ReadKey();

        }
    }
}            