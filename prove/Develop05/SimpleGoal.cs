using System.Reflection;

class SimpleGoal : Goal
{
    private bool _completed;
    public SimpleGoal(string title, string description, int points, bool completed) : base(title, description, points)
    {
        //initializes a basic simple goal
        _completed = completed;
        //checks to see if its been completed already and gives points if it has
        if (_completed)
        {
            SetTotalPoints(_points);
        }
    }
    public override void CompleteGoal()
    {
        //Overridden CompleteGoal method checks to see if the goal has been completed before adding points
        if (!_completed)
        {
            SetTotalPoints(_points);
            _completed = true;
        }
    }
    public override void Display()
    {
        //Overridden display method checks to see if its been completed before choosing what to display.
        if (_completed)
        {
            Console.WriteLine($"[x] {_title} ({_description})");
        }
        else
        {
            Console.WriteLine($"[ ] {_title} ({_description})");
        }
    }
    public override string PrintToSave()
    {
        //Overridden PrintToSave method that formats based on the attributes of the SimpleGoal child class.
        return $"{_title},{_description},{_points},{_completed}";
    }
}