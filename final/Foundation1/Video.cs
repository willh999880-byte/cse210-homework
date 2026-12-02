using System.ComponentModel.DataAnnotations;

 public class Video
{
    string _title;
    string _author;
    
    List<Comments> _comments;
    int _duration;


    public Video(string title, string author, int seconds)
    {
        _title = title;

        _author = author;

        _comments = new List<Comments>();

        _duration = seconds;
    }


    public void Addcomment(Comments comment)
    {
        _comments.Add(comment);
    }

    public int Totalcomments()
    {
        return _comments.Count(); 
    }

    public void Displayinfo()
    {
        Console.WriteLine($"{_title}, {_author}, {_duration},{Totalcomments()}");
        foreach(Comments comment in _comments)
        {
            comment.Displaycomment();
        }
            
    }


}