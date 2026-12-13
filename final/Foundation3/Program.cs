using System;

class Program
{
    static void Main()
    {
       Addresses address1 = new Addresses("270 south mary lane");
       Console.WriteLine($"{address1.GetAddress()}");
       Event event1 = new Lectures("George Washington",100,address1);


       Console.WriteLine($"{event1.EventDetails()}");
    }
}