public class Swimming : Activity
{
    private int _laps;

    public Swimming(int laps):base("10 October, 2004", 10)
    {
        _laps = laps;
    }
     public override double GetDistance()
    {
        double total_distance = ((_laps * 50) / 1000.0) * 0.62;

        return total_distance;
    }


    public override double GetSpeed()
    {
        double speed = (GetDistance()/Getlength()) * 60;

        return speed;
    }


    public override double GetPace()
    {
        double user_pace = Getlength() /GetDistance();
        return user_pace;
    }
}