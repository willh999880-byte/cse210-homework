public abstract class Event
{
    private string _event;

    private  string _description;

    private string _date;

    private int _time;

    private string _address;

    public Event(string plan, string description, string date, int time, string address)
    {
        _event = plan;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        
    }


    public string Getevent()
    {
        return _event;
    }

    public virtual string EventDetails()
    {
        return "";
    }

    public string StandardDetails()
    {
        return $"";

    }

    public string ShortDescription()
    {
        return $"";
    }
}