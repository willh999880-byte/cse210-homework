

public class Order
{
    private Customer _Customer;

    private List<Product> _Products;    


    public Order(Customer Customer, List<Product> products)
    {
        _Customer = Customer;
        _Products = products;

    }

    public void TotalPrice()
    {
        double totalprice = 0;
        foreach (Product product in _Products)
        {
            double cost = product.ProductCost();
            totalprice = totalprice += cost;

        }
        
        if (_Customer.CheckIfInUSA(_Customer.GetAddress()) == true)
            {
                totalprice = totalprice + 5;
                Console.WriteLine($"Total: {totalprice}");   
            }
        else
        {
            totalprice = totalprice + 35;
            Console.WriteLine($"Total: {totalprice}");
        }
        
    }


    public string GetShippingLabel()
    {
        return $"Customer: {_Customer.GetCustomerName()}\nAddress: {_Customer.GetAddress()}";
    
    }

    public string GetPackingLabel()
    {    
        string packinglabel = "";  
        foreach (Product product in _Products)
        {
            packinglabel += $"Product: {product.GetProductName()}" + $"  productid: {product.GetProductID()}\n";
           
        }

        return packinglabel;
    }
}