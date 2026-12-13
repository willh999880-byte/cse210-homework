
public class Lectures:Event
{
    private string _speaker;
    private int _capacity;

    public Lectures(string speaker, int capacity, Addresses address) : base("Lecture", "Has a speaker and a limited capacity", "10/07/2027", 10, address)
    {
        _speaker = speaker;
        _capacity = capacity;

    }

    public override string StandardDetails()
    {
        return $"Title:{_speaker}'s Lecture capactity: {_capacity} people Lecture Description:{GetDescription()} Date:{GetDate()} Time:{GetTime()} Address:{GetAddresses().GetAddress()}";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Lectures Title:{_speaker}'s Lecture Date:{GetDate()}";
    }
}