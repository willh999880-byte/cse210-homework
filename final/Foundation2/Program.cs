
class Program
{
    static void Main()
    {
        
        Address address1 = new Address("201 South Myers street","Rexberg","Idaho","USA");
        Product product1 = new Product("Oreos","U76D",2.78,1);
        Customer customer1 = new Customer("Brayden", address1);
        Product product2 = new Product ("Milk","HOORA",3.30,10);
        List<Product> products = [];
        products.Add(product1);
        products.Add(product2);
        Order order1 = new Order(customer1,products);
        Console.WriteLine(address1.In_USA());
        Console.WriteLine(product1.ProductCost());
        Console.WriteLine(address1.GetAddressString());
        order1.TotalPrice();
        Console.WriteLine(order1.GetPackingLabel());
    }
}