using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("What is your grade percentage? ");
        string percentage = Console.ReadLine();

        int grade = int.Parse(percentage);
        string letter;

// Letter

        if (grade >= 90)
        {
            letter = "A";
        }
        else if (grade >= 80)
        {
            letter = "B";
        }
        else if (grade >= 70)
        {
            letter = "C";
        }
        else if (grade >= 60)
        {
            letter = "D";
        }
        else
        {
            letter = "F";
        }

// sign

        string sign = "";

        int reminder = grade % 10;

        if (reminder >= 7)
        {
            sign = "+";
        }
        else if (reminder < 3 && reminder > 0)
        {
            sign = "-";
        }

// Remove sign in A+ F+ F-

        if ((letter == "A" && sign == "+") || letter == "F")
        {
            sign = "";
        }

// Print grade

        if (grade >= 70)
        {
            Console.WriteLine($"Good job. You have {letter}{sign}");
        }
        else
        {
            Console.WriteLine($"Keep working. Your grade is {letter}{sign}");
        }
    }
}