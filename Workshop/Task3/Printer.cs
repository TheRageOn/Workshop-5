using System;

public class Printer
{
    // Print string message
    public void Print(string message)
    {
        Console.WriteLine("Message: " + message);
    }

    // Print integer number
    public void Print(int number)
    {
        Console.WriteLine("Number: " + number);
    }

    // Print message multiple times
    public void Print(string message, int count)
    {
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine($"{i}. {message}");
        }
    }
}
