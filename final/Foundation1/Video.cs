class Video()
{
    public List<Comment> _comments;
    public string _title;
    public string _author;
    public int _length;
    public Video(string title, string author, int length) : this()
    {
        _comments = [];
        _title = title;
        _author = author;
        _length = length;
    }
    public void Display()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length of Video (in seconds): {_length}");
        Console.WriteLine($"Number of comments: {GetNumComments()}");
        Console.WriteLine();
        foreach (Comment comment in _comments)
        {
            comment.Display();
        }
        Console.WriteLine();
    }
    public int GetNumComments()
    {
        int num = _comments.Count;
        return num;
    }
}