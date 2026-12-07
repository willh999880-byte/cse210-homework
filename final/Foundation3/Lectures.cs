public class Lectures:Event
{
    private string _speaker;
    private int _capacity;

    public Lectures(string speaker, int capacity) : base("Lecture", "Has a speaker and a limited capacity", "10/07/2027", 10, "189 south jerry street")
    {
        _speaker = speaker;
        _capacity = capacity;

    }


}