using System.Reflection.Metadata;

public class Lectures:Event
{
    private string _speaker;
    private int _capacity;

    public Lectures(string speaker, int capacity, Addresses address) : base("Lecture", "Has a speaker and a limited capacity", "10/07/2027", 10, address)
    {
        _speaker = speaker;
        _capacity = capacity;

    }

    public override string EventDetails()
    {
        return $"";
    }

    public override string StandardDetails()
    {
        return"";
    }

    public override string ShortDescription()
    {
        return "";
    }
}