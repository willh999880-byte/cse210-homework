using System;

class Program
{
    static void Main()
    {
       Addresses address1 = new Addresses("270 south mary lane");
       Addresses address2 = new Addresses("374 north washington drive");
       Addresses address3 = new Addresses("197 Stolen street");

       Event event1 = new Lectures("George Washington",100,address1);
       Event event2 = new Receptions("Resend@gmail.com", address2);
       Event event3 = new OutdoorGatherings("Rainy",address3);

       Console.WriteLine($"{event1.EventDetails()}\n{event1.ShortDescription()}\n");
       Console.WriteLine($"{event2.EventDetails()}\n{event2.ShortDescription()}\n");
       Console.WriteLine($"{event3.EventDetails()}\n{event3.ShortDescription()}\n");
    }
}