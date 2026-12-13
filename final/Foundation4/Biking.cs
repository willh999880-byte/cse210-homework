public class Biking : Activity
{
    private double _speed;

    public Biking(double speed) : base("1/1/1996",1000)
    {
        _speed = speed;
    }

     public override double GetDistance()
    {
        double total_distance =  * 50 / 1000 * 0.62;

        return total_distance;
    }


    public override double GetSpeed()
    {
        _speed = (GetDistance()/Getlength()) * 60;

        return _speed;
    }


    public override double GetPace()
    {
        double user_pace = 60 / _speed;
        return user_pace;
    }
}