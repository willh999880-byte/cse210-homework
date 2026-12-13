public class Receptions : Event
{
    private string _RSVP;


    public Receptions(string rsvp, Addresses address) : base("Reception", "Reservation required", "10/07/2027", 10, address)
    {
        _RSVP = rsvp;

    }


    public override string EventSpecificDetails()
    {
        return $"Event Type:Reception\n RSVP Email:{_RSVP}";
    }
     public override string StandardDetails()
    {
        return $"Title:{GetTitle()}\nReception Description:{GetDescription()} \nDate:{GetDate()} \nTime:{GetTime()} \nAddress:{GetAddresses().GetAddress()}";
    }

    public override string ShortDescription()
    {
        return $"Event Type:Reception \nTitle:{GetTitle()} Reception Date:{GetDate()}";
    }

}