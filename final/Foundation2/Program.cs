
class Program
{
    static void Main()
    {
        
        Address address1 = new Address("201 South Myers street","Rexberg","Idaho","USA");

        Console.WriteLine(address1.In_USA());

        Console.WriteLine(address1.GetAddressString());
    }
}