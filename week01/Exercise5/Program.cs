using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        DisplayWelcome();
        string name2 = PromptUserName();
        int number2 = PromptUserNumber();
        int last2 = SquareNumber(number2);
        DisplayResult(name2, last2);
    }

    static void DisplayWelcome()
    {
        Console.WriteLine("Welcome to the program!");
    }

    static string PromptUserName()
    {
        Console.Write("Please enter your name: ");
        string name = Console.ReadLine();

        return name;
    }

    static int PromptUserNumber()
    {
        Console.Write("Please enter your favorite number: ");
        string numberString = Console.ReadLine();
        int number = int.Parse(numberString);

        return number;
    }

    static int SquareNumber(int square)
    {
        int last = square * square;
        return last;
    }

    static void DisplayResult(string namePrint, int squarePrint)
    {
        Console.WriteLine($"{namePrint}, the square of your number is {squarePrint}");
    }
}