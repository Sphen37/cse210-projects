using System.ComponentModel.DataAnnotations;

class ListGoal : Goal
{
    private bool _completed;
    private int _timesCompleted;
    private int _bonusThreshold;
    private int _bonusScore;
    public ListGoal(string title, string description, int points, int bonusThreshold, int bonusScore, int timesCompleted) : base(title, description, points)
    {
        //initializes attributes of a ListGoal
        _timesCompleted = timesCompleted;
        _bonusScore = bonusScore;
        _bonusThreshold = bonusThreshold;
        //This checks to see if the information being added is a preloaded goal
        if (_timesCompleted != 0)
        {
            for (int i = 0; i<_timesCompleted; i++)
            {
                SetTotalPoints(_points);
            }
            if (_timesCompleted == _bonusThreshold)
            {
                SetTotalPoints(_bonusScore);
                _completed = true;
            }
            else
            {
                _completed = false;
            }
        }
        else
        {
            _completed = false;
        }
    }
    public override void CompleteGoal()
    {
        //Overridden CompletGoal method that Checks if the goal is already completed before adding more points
        if (!_completed)
        {
            SetTotalPoints(_points);
            _timesCompleted++;
            //Makes sure to add the bonus points if the goal is completed an amount of times equal to its bonus threshold
            if (_timesCompleted == _bonusThreshold)
            {
                SetTotalPoints(_bonusScore);
                _completed = true;
            }
        }  
    }
    public override void Display()
    {
        //Overridden display method that checks to make sure the goal is completed or not before displaying its information
        if (_completed)
        {
            Console.WriteLine($"[x] {_title} ({_description}) -- Currently completed {_timesCompleted}/{_bonusThreshold}");        
        }
        else
        {
            Console.WriteLine($"[ ] {_title} ({_description}) -- Currently completed {_timesCompleted}/{_bonusThreshold}");
        }
    }
    public override string PrintToSave()
    {
        //Overridden PrintToSave method for formatting the information specifically in the ListGoal child class.
        return $"{_title},{_description},{_points},{_bonusScore},{_bonusThreshold},{_timesCompleted}";
    }
}