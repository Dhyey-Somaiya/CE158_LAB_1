using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Student Grade Calculator ---");
        double totalMarks = 0;
        int totalSubjects = 5;

        for (int i = 1; i <= totalSubjects; i++)
        {
            double marks = -1;
            while (marks < 0 || marks > 100)
            {
                Console.Write($"Enter marks for Subject {i} (0-100): ");
                string input = Console.ReadLine();

                if (!double.TryParse(input, out marks) || marks < 0 || marks > 100)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number between 0 and 100.");
                    marks = -1; // Reset loop condition flag
                }
            }
            totalMarks += marks;
        }

        double percentage = (totalMarks / (totalSubjects * 100)) * 100;
        string grade;

        // Grading Criteria
        if (percentage >= 90) grade = "A+";
        else if (percentage >= 80) grade = "A";
        else if (percentage >= 70) grade = "B";
        else if (percentage >= 60) grade = "C";
        else if (percentage >= 50) grade = "D";
        else grade = "F (Fail)";

        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Total Marks: {totalMarks} / 500");
        Console.WriteLine($"Percentage: {percentage:F2}%");
        Console.WriteLine($"Grade: {grade}");
    }
}