
public class Lectures:Event
{
    private string _speaker;
    private int _capacity;

    public Lectures(string speaker, int capacity, Addresses address) : base("Bryan's Lecture", "Has a speaker and a limited capacity", "10/07/2027", 10, address)
    {
        _speaker = speaker;
        _capacity = capacity;

    }

    public override string StandardDetails()
    {
        return $"Title:{GetTitle()}\nLecture Description:{GetDescription()} \nDate:{GetDate()} \nTime:{GetTime()} \nAddress:{GetAddresses().GetAddress()}\n";
    }

    public override string EventSpecificDetails()
    {
        return $"Event Type:{GetType()}\nSpeaker: {_speaker} \nMax Capacity: {_capacity}\n";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Lecture\nTitle:{GetTitle()} Date:{GetDate()}";
    }
}