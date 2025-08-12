using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter your Quiz Scores:");

        int quiz1 = GetScore("Quiz 1: ");
        int quiz2 = GetScore("Quiz 2: ");
        int quiz3 = GetScore("Quiz 3: ");

        double average = (quiz1 + quiz2 + quiz3) / 3.0;

        string remark = average >= 90 ? "Excellent"
                        : average >= 75 ? "Good Job"
                        : "Needs Improvement";

        Console.WriteLine($"Your average score is {average:F2}. Remark: {remark}");
    }

    static int GetScore(string prompt)
    {
        Console.Write(prompt);
        return int.Parse(Console.ReadLine());
    }
}
