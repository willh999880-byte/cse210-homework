public class Activity
{
private string _date;
private int  _length;


    public Activity(string date, int length)
    {
        _date = date;
        _length = length;
    }

    public int Getlength()
    {
        return _length;
    }

    public virtual double GetDistance()
    {
         double total_distance =_laps * 50 / 1000 * 0.62;

        return total_distance;
        
    }

    public virtual double GetSpeed()
    {
        double speed = (GetDistance()/Getlength()) * 60;

        return speed;
    }

    public virtual double GetPace();


    public string GetSummary()
    {
        return $"{_date}";
    }


  
}