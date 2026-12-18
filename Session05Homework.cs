namespace MyProject 
{

    class Program
    {
        
        static void Main(string[] args)
        {

            // ==== Exercise 1 ====//

            Console.Write("Enter a number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if( num==0 )
            {
                Console.WriteLine("The number is zero.");
            }
            else
            {
                if( num>0 )
                {
                    Console.WriteLine($"{num} is positive.");
                }
                else
                {
                    Console.WriteLine($"{num} is negative.");
                }
            }


            // ==== Exercise 2 ====//

            string correctUser = "admin";
            string correctPass = "1234";

            Console.Write("Username: ");
            string user = Console.ReadLine();
            if( user == correctUser )
            {
                Console.Write("Password: ");
                string pass = Console.ReadLine();
                if( pass == correctPass )
                {
                    Console.WriteLine($"Welcome, {user}!");
                }
                else
                {
                    Console.WriteLine("Wrong password.");
                }
            }
            else
            {
                Console.WriteLine("User not found.");
                
            }

            // ==== Exercise 3 ====//

            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            string status =age>=18 ? "Adult" : "Minor";
            Console.WriteLine($"you are: {status}");


            // ==== Exercise 4 ====//

            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int b =Convert.ToInt32(Console.ReadLine());

            int max = a>b ? a : b;
            Console.WriteLine($"The bigger number is: {max}");


        }
    }
}            