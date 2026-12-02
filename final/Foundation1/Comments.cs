public class Comments
{
    private string _text;

    private string _commenter;


    public Comments(string text, string commenter)
    {
        _text = text;
        
        _commenter = commenter;
    }

    public void Displaycomment()
    {
        Console.WriteLine($"{_commenter}: {_text}");
    }
}