using System;

class Program
{
    static void Main()
    {

        Activity activity1 = new Running(12.0);
        Console.WriteLine($"{activity1.GetSummary()}");
    }
}