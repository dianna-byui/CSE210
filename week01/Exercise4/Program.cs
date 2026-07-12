using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a list of numbers. Type 0 when finish");

        string listString = "";
        int listNumber = -1;
        List<int> numbers = new List<int>();

        do
        {
            Console.Write("Enter number: ");
            listString = Console.ReadLine();

            listNumber = int.Parse(listString);

            if (listNumber != 0)
            {
                numbers.Add(listNumber);
            }
            
        } while (listNumber != 0);

// Sum
        int sum = 0;
        int max = 0;
        int min = numbers[0];
        

        foreach (int num in numbers)
        {
            sum += num;

            if (max < num)
            {
                max = num;
            }

            if (min > num && num > 0)
            {
                min = num;
                Console.WriteLine($"minminmin: {min}");
            }
        }

        float ave = (float)sum/numbers.Count;

        Console.WriteLine($"The Sum is: {sum}");
        Console.WriteLine($"The Average is: {ave}");
        Console.WriteLine($"The largest number is: {max}");
        Console.WriteLine($"The smallest positive number is: {min}");

        numbers.Sort();
        // numbers.Reverse();
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}