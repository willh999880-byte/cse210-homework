using System;

class Program
{
    static void Main()
    {

        Activity activity1 = new Running(12.0);
        Activity activity2 = new Biking(300.0);
        Activity activity3 = new Swimming(400);
        Console.WriteLine($"{activity1.GetSummary()}\n");

        Console.WriteLine($"{activity2.GetSummary()}\n");

        Console.WriteLine($"{activity3.GetSummary()}");
    }
}