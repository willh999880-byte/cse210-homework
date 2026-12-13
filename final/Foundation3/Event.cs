public abstract class Event
{
    private string _event;

    private  string _description;

    private string _date;

    private int _time;

    private Addresses _address;

    public Event(string Type, string description, string date, int time, Addresses address)
    {
        _event = Type;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        
    }


    public string Getevent()
    {
        return _event;
    }

    public string GetDate()
    {
        return _date;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetTime()
    {
        return _time;
    }

    public Addresses GetAddresses()
    {


        
        return _address; 
    }

    public string EventDetails()
    {
        return $"{ShortDescription()}: {StandardDetails()} ";
    }

    public abstract string StandardDetails();

    public abstract string ShortDescription();
}