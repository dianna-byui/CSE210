using System;

class Program
{
    static void Main(string[] args)
    {

        string answerd = "n";

        do
        {
            Random rnd = new Random();
            int magicNumber = rnd.Next(1,101);

            Console.WriteLine($"Magic Number: {magicNumber}");

            int number = 0;
            int guesses = 0;

            do
            {
                Console.Write("What is your guess? ");
                string guessNumber = Console.ReadLine();

                guesses++;
                number = int.Parse(guessNumber);


                if (number < magicNumber)
                {
                    Console.WriteLine("Higher");
                }

                else if (number > magicNumber)
                {
                    Console.WriteLine("Lower");
                }

            } while (number != magicNumber);

            Console.WriteLine($"You guess it in {guesses} times");

            Console.Write("Do you want to play again y/n ? ");
            answerd = Console.ReadLine();
        } while (answerd == "y");
        
    }
}