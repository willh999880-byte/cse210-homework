
public class Running:Activity
{
    private double _distance;

    public Running(double distance):base("21 December, 1956", 10)
    {
        _distance = distance;
    }


    public override double GetDistance()
    {
        return _distance;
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