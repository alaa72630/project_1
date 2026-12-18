using System;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;

namespace MyProject 
{

    class Program
    {
        
        static void Main(string[] args)
        {
            
            // ==== Exercise 1 ====

            int a,b;
            Console.Write("Enter first number: ");
            a=Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            b=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"a==b : {a==b}");
            Console.WriteLine($"a!=b : {a!=b}");
            Console.WriteLine($"a>b : {a>b}");
            Console.WriteLine($"a<b : {a<b}");
            Console.WriteLine($"a>=b : {a>=b}");
            Console.WriteLine($"a<=b : {a<=b}");

            if(a>b)
            {
                Console.WriteLine("Result: a is bigger than b");
            }    
            else if(a<b)
            {
                Console.WriteLine("Result: b is bigger than a");
            }
            else
            {
                Console.WriteLine("Result: Both numbers are equal");
            }    

            // ==== Exercise 2 ====


            int grade;
            Console.Write("Enter your grade: ");
            grade = Convert.ToInt32(Console.ReadLine());
            if( grade<0 || grade>100)
            {
                Console.WriteLine("Invalid grade!");
            }
            else if(grade>=90)
            {
                Console.WriteLine("A");
            }
            else if(grade>=80)
            {
                Console.WriteLine("B");
            }
            else if(grade>=70)
            {
                Console.WriteLine("C");
            }
            else if(grade>=60)
            {
                Console.WriteLine("D");
            }
            else
            {
                Console.WriteLine("F");
            }

            // ==== Exercise 3 ==== 

            string correctUser = "admin";
            string correctPass = "1234";

            Console.Write("Username: ");
            string user = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();
            if (user == correctUser && pass == correctPass)
            {
                Console.WriteLine($"Welcome, {user}!");
            }
            else
            {
                Console.WriteLine("Wrong username or password.");
            }

            // ==== Exercise 4 ==== 

            Console.Write("Enter a day: ");
            string day = Console.ReadLine();

            if( day=="Friday" || day=="Saturday" )
            {
                Console.WriteLine($"{day} is a weekend day.");
            }
            else
            {
                Console.WriteLine($"{day} is a work day.");
            }


            // ==== Exercise 5 ==== 

            Console.Write("Enter temperature: ");
            int temp = Convert.ToInt32(Console.ReadLine());

            if( temp<0 )
            {
                Console.WriteLine("Weather: Freezing");
            }
            else if( temp>=0 && temp<=15 )
            {
                Console.WriteLine("Weather: Cold");
            }
            else if( temp>15 && temp<=25 )
            {
                Console.WriteLine("Weather: Nice");
            }
            else 
            {
                Console.WriteLine("Weather: Hot");
            }

            bool isComfortable = temp >= 18 && temp <= 24;
            if(!isComfortable)
            {
                Console.WriteLine("Tip:  adjust the AC.");
            }
            else
            {
                Console.WriteLine("Perfect temperature!");
            }

            // ==== Exercise 6 ====

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            string category;
            int price;

            if( age>=0 && age<=4)
            {
                category ="Baby";
                price = 0;
            }
            else if( age>=5 && age<=12)
            {
                category ="Child";
                price = 3;
            }
            else if( age>=13 && age<=59)
            {
                category ="Adult";
                price = 7;
            }
            else
            {
                category ="Senior";
                price = 4;
            }
            Console.WriteLine($"Category: {category}");
            Console.Write("Do you have a student card? (yes/no): ");
            string card =Console.ReadLine();

            if ( (card=="yes" || card=="Yes") && category=="Adult" )
            {
                price -=2;
                Console.WriteLine("Student discount applied: -2$ ");
            }
            Console.WriteLine($"Total price: {price}$");


            // ==== Exercise ** ====

            Console.Write("Enter a whole number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if( num%2 == 0 )
            {
                Console.WriteLine($"{num} is even");
            }
            else
            {
                Console.WriteLine($"{num} is odd");
            }

            if( num%5 == 0 )
            {
                Console.WriteLine($"{num} is a multiple of 5.");
            }
            else
            {
                Console.WriteLine($"{num} is not a multiple of 5.");
            }


        }
    }
}    