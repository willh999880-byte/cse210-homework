using System.Security.Cryptography.X509Certificates;

public class Running:Activity
{
    private double _distance;

    public Running(double distance):base("10/12/2027", 10)
    {
        _distance = distance;
    }


    public override double GetDistance()
    {
         double total_distance = ((_distance * 50) / 1000.0) * 0.62;

        return total_distance;
    }


    public override double GetSpeed()
    {
        double speed = (GetDistance()/Getlength()) * 60;

        return speed;
    }


    public override double GetPace()
    {
        double user_pace = Getlength() /_distance;
        return user_pace;
    }
}