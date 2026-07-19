using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Number Guessing Game ---");

        // Define a secret number
        int secretNumber = 42;
        int guess = 0;
        int attempts = 0;

        Console.WriteLine("I have chosen a secret number. Try to guess it!");

        while (guess != secretNumber)
        {
            Console.Write("Enter your guess: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out guess))
            {
                Console.WriteLine("Please enter a valid whole number.");
                continue;
            }

            attempts++;

            if (guess > secretNumber)
            {
                Console.WriteLine("Too high! Try again.");
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("Too low! Try again.");
            }
            else
            {
                Console.WriteLine($"\nCongratulations! You guessed the correct number: {secretNumber}");
                Console.WriteLine($"Total attempts taken: {attempts}");
            }
        }
    }
}