using System;
class Program2
{
    static void Main(string[] args)
    {

        do
        {
            double num1 = 0;
            double num2 = 0;
            double results = 0;

            Console.WriteLine("-------------------");
            Console.WriteLine("CALCULATOR PROGRAM");
            Console.WriteLine("-------------------");

            Console.Write("Enter number 1: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter number 2: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter an option: ");
            Console.WriteLine("\t+ : Addition");
            Console.WriteLine("\t- : Subtraction");
            Console.WriteLine("\t* : Multiplication");
            Console.WriteLine("\t/ : Division");
            Console.Write("Enter an option: ");


            switch (Console.ReadLine())
            {

                case "+":
                    results = num1 + num2;
                    Console.WriteLine($"Your reslts: {num1} + {num2} = " + results);
                    break;

                case "-":
                    results = num1 - num2;
                    Console.WriteLine($"Your reslts: {num1} - {num2} = " + results);
                    break;

                case "*":
                    results = num1 * num2;
                    Console.WriteLine($"Your reslts: {num1} * {num2} = " + results);
                    break;

                case "/":
                    results = num1 / num2;
                    Console.WriteLine($"Your reslts: {num1} / {num2} = " + results);
                    break;

                default:
                    Console.WriteLine("That was not a valid option");
                    break;

            }
            Console.Write("Would you like to continue? (Y = Yes, N = No): ");

        } while (Console.ReadLine().ToUpper() == "Y");

        Console.WriteLine("Bye");


    }

}
