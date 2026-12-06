using System.Net.Http.Headers;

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