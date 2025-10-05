// See https://aka.ms/new-console-template for more information

using System;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            char op;


            Console.WriteLine("Welcome to Calculator!");

            Console.WriteLine("Enter your first number: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Operation (+, -, *, /):");
            op = Convert.ToChar(Console.ReadLine());

            Console.WriteLine("Enter your second number: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            bool valid = true;
            int total = 0;

            switch (op)
            {
                case '+':
                    total = num1 + num2;
                    break;
                case '-':
                    total = num1 - num2;
                    break;
                case '*':
                    total = num1 * num2;
                    break;
                case '/':
                    total = num1 / num2;
                    break;
                default:
                    Console.WriteLine("Invalid Operator! Please choose valid operation.");
                    valid = false;
                    break;
            }

            if (valid)
                Console.WriteLine("The answer is " + total);
            Console.WriteLine("Thank you for using calculator");

            Console.ReadKey();
        }
    }
}

