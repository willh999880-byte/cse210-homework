

public class Order
{
    private string _Customer;

    private List<Product> _Products;    


    public Order(string Customer, List<Product> products)
    {
        _Customer = Customer;
        _Products = products;

    }

    public void TotalPrice()
    {
        double totalprice = 0;
        foreach (Product product in _Products)
        {
            product.ProductCost();
        }

        Console.WriteLine($"Total: {totalprice}");
    }


    public string GetShippingLabel()
    {
        return "";
    
    }

    public string GetProductLabel()
    {
        return "";
    }
}