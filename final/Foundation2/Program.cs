
class Program
{
    static void Main()
    {
        
        Address address1 = new Address("201 South Myers street","Rexberg","Idaho","USA");
        Product product1 = new Product("Oreos","U76D",2.78,1);
        Console.WriteLine(address1.In_USA());
        Console.WriteLine(product1.ProductCost());
        Console.WriteLine(address1.GetAddressString());
    }
}