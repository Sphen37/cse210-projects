class EternalGoal : Goal
{
    private int _progress;
    public EternalGoal(string title, string description, int points) : base(title, description, points)
    {
        //Basic initialization for the EternalGoal class
        _progress = 0;
    }
    public EternalGoal(string title, string description, int points, int progress) : base(title, description, points)
    {
        //Special initialization for the EternalGoal class for when you are loading from a file.
        if (progress > 0)
        {
            _progress = progress;
            for (int i = 0; i < _progress; i++)
            {
                SetTotalPoints(_points);
            }
        }
        else
        {
            _progress = progress;
        }
    }
    public override void CompleteGoal()
    {
        //Overridden total point setter for when marking a goal as accomplished
        SetTotalPoints(_points);
        _progress++;
    }
    public override void Display()
    {
        //Overridden display method for the EternalGoal class
        Console.WriteLine($"[ ] {_title} ({_description})");
    }
    public override string PrintToSave()
    {
        //Overridden PrintToSave method for formatting the EternalGoal child class.
        return $"{_title},{_description},{_points},{_progress}";
    }
}