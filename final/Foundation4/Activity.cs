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
         double total_distance = 110 *2;

        return total_distance;
        
    }

    public virtual double GetSpeed()
    {
        double speed = (GetDistance()/Getlength()) * 60;

        return speed;
    }

    public virtual double GetPace()
    {
        double user_pace = 60/4;
        return user_pace;
    }


    public string GetSummary()
    {
        return $"{_date} {GetType()}({_length}min)- Distance {GetDistance():F1} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }


  
}