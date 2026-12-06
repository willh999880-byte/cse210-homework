using System.ComponentModel;

public class Customer
{
    private string _name;

    private string _address;

    public Customer(string name, string address)
    {
        _name = name;

        _address = address;

    }

    public bool CheckCountry(string country)
    {
        bool In_USA = false;

        if (country == "USA")
        {
            In_USA = true;
            
        }

        return In_USA;
    }
}