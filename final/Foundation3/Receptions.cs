public class Receptions : Event
{
    private string _RSVP;


    public Receptions(string rsvp, Addresses address) : base("Reception", "Sends a thing to email", "10/07/2027", 10, address)
    {
        _RSVP = rsvp;

    }


    public override string EventSpecificDetails()
    {
        return $"Event Type:Reception\n RSVP Email:{_RSVP}";
    }
     public override string StandardDetails()
    {
        return $"Title:{GetTitle()} Reception Description:{GetDescription()} Date:{GetDate()} Time:{GetTime()} Address:{GetAddresses().GetAddress()}";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Reception  Title:{GetTitle()} Reception Date:{GetDate()}";
    }

}