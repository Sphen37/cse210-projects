using System.ComponentModel.DataAnnotations;

abstract class Goal
{
    protected string _title;
    protected string _description;
    protected int _points;
    private int _totalPoints;
    public Goal(string title, string description, int points)
    {
        //initialization for the base class attributes
        _title = title;
        _description = description;
        _points = points;
    }
    public abstract void CompleteGoal();
    public abstract void Display();
    public string GetTitle()
    {
        //returns whatever the title of a goal is
        return _title;
    }
    public void SetTotalPoints(int points)
    {
        //increments the total points counter based on how many points are earned
        _totalPoints += points;
    }
    public int GetTotalScore()
    {
        //returns the total amount of points currently attached to a goal
        return _totalPoints;
    }
    public abstract string PrintToSave();
}