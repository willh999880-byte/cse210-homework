public class Address
{
    private string _street;

    private string _city;

    private string _state;

    private string _country;

    public Address(string street, string city, string state, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _country = country;
    }


    public string GetAddressString(string street, string city, string state, string country)
    {
       
         string AddressString = ($"Address: {street} {city}, {state}, {country}");

         return AddressString;
    }

    public string GetCountry()
    {
        return _country;
    }


}