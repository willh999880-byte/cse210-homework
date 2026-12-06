public class Product
{
    private string _name;
    private string _Productid;
    private double _Priceperunit;
    private int _Quantity;

    public Product(string name, string id, double priceperunit, int quantity)
    {
     _name = name;
     _Productid = id;
     _Priceperunit = priceperunit;
     _Quantity = quantity;

    }

    public double ProductCost()
    {
        double total_cost = (_Priceperunit * _Quantity); 

        return total_cost;
    }

    public string GetProductName()
    {
        return _name;
    }

    public string GetProductID()
    {
        return _Productid;
    }

    //public GETTERS() TODO
    //Public SETTERS() TODO


    
}