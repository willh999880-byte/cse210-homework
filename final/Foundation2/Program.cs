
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
        
        
        
        Address address2 = new Address("1068 no mans land","La Municipalidad", "Santiago", "Chile"); 
        Customer customer2 = new Customer("Sam",address2 );
        Product product3 = new Product("Tennis Shoe","TE1NS", 15.3,1);
        Product product4 = new Product("Mouse", "MAU5E", 12.48,1);
        List<Product> products_list_2 = [];
        products_list_2.Add(product3);
        products_list_2.Add(product4);
        Order order2 = new Order(customer2,products_list_2);



        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine(order1.GetPackingLabel());
        order1.TotalPrice();
        
        Console.WriteLine();


        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine(order2.GetPackingLabel());
        order2.TotalPrice();



    }
}