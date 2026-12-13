public abstract class Event
{
    private string _event;

    private  string _description;

    private string _date;

    private int _time;

    private Addresses _address;

    public Event(string Title, string description, string date, int time, Addresses address)
    {
        _event = Title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        
    }


    public string GetTitle()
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
        return $"{EventSpecificDetails()}\n{StandardDetails()}";
    }

    public abstract string EventSpecificDetails();

    public abstract string StandardDetails();

    public abstract string ShortDescription();
}