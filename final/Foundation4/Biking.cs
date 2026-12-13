public class Biking : Activity
{
    private double _speed;

    public Biking(double speed) : base("01 January, 1996",1000)
    {
        _speed = speed;
    }

     public override double GetDistance()
    {
        double _time = Getlength() /60;

        return _speed * _time;
    }


    public override double GetSpeed()
    {
        return _speed;
    }


    public override double GetPace()
    {
        double user_pace = 60 / _speed;
        return user_pace;
    }
}