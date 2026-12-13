public class OutdoorGatherings : Event
{


    private string _weather;


    public OutdoorGatherings(string weather, Addresses address):base("Outdoor Gathering", "An event set to take place outdoors", "10/07/2027", 10, address)
    {
        _weather = weather;
    }

     public override string EventSpecificDetails()
    {
        return $"Weather: {_weather}";
    }
     public override string StandardDetails()
    {
        return $"Title:{GetType} Event Description:{GetDescription()} Date:{GetDate()} Time:{GetTime()} Address:{GetAddresses().GetAddress()}";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Outdoor Gathering   Weather:{_weather}   Gathering Date:{GetDate()}";
    }
}
