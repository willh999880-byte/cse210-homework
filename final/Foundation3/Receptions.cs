public class Receptions : Event
{
    private string _RSVP;


    public Receptions(string rsvp, Addresses address) : base("Reception", "Sends a thing to email", "10/07/2027", 10, address)
    {
        _RSVP = rsvp;

    }


    public override string EventSpecificDetails()
    {
        return $"RSVP Email: {_RSVP}";
    }
     public override string StandardDetails()
    {
        return $"Title:{_RSVP}'s Reception Description:{GetDescription()} Date:{GetDate()} Time:{GetTime()} Address:{GetAddresses().GetAddress()}";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Reception  Title:{_RSVP} Reception Date:{GetDate()}";
    }

}