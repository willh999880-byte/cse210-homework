public class OutdoorGatherings : Event
{


    private string _weather;


    public OutdoorGatherings(string weather, Addresses address):base("Outdoor Gathering", "An event set to take place outdoors", "10/07/2027", 10, address)
    {
        _weather = weather;
    }

     public override string EventSpecificDetails()
    {
        return $"Event Type:Outdoor Gathering\nWeather: {_weather}\n";
    }
     public override string StandardDetails()
    {
        return $"Title:{GetTitle()} \nEvent Description:{GetDescription()}\nDate:{GetDate()} \nTime:{GetTime()} \nAddress:{GetAddresses().GetAddress()}\n";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Outdoor Gathering \nTitle:{GetTitle()} Gathering Date:{GetDate()}";
    }
}
