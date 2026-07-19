using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Menu-Driven Calculator ---");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.WriteLine("5. Modulus");
        Console.Write("Select an option (1-5): ");

        string choice = Console.ReadLine();

        if (choice != "1" && choice != "2" && choice != "3" && choice != "4" && choice != "5")
        {
            Console.WriteLine("Invalid option selected. Exiting program.");
            return;
        }

        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double result = 0;
        bool validOperation = true;

        switch (choice)
        {
            case "1":
                result = num1 + num2;
                Console.WriteLine($"Result: {num1} + {num2} = {result}");
                break;
            case "2":
                result = num1 - num2;
                Console.WriteLine($"Result: {num1} - {num2} = {result}");
                break;
            case "3":
                result = num1 * num2;
                Console.WriteLine($"Result: {num1} * {num2} = {result}");
                break;
            case "4":
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Division by zero is not allowed.");
                    validOperation = false;
                }
                else
                {
                    result = num1 / num2;
                    Console.WriteLine($"Result: {num1} / {num2} = {result}");
                }
                break;
            case "5":
                if (num2 == 0)
                {
                    Console.WriteLine("Error: Modulus by zero is not allowed.");
                    validOperation = false;
                }
                else
                {
                    result = num1 % num2;
                    Console.WriteLine($"Result: {num1} % {num2} = {result}");
                }
                break;
        }
    }
}