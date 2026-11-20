class Level
{
    //This class and all functions and references related to it are what I did for my exceeding requirements
    private string _status;
    public Level(int points)
    {
        //initializes the _status attribute based on the total amount of points a user has
        if (points < 100)
        {
            _status = "noob among noobs";
        }
        else if(150 > points && points > 100)
        {
            _status = "just noob";
        }
        else if(300 > points && points > 150)
        {
            _status = "intermediate noob";
        }
        else if(500 > points && points > 300)
        {
            _status = "master noob";
        }
        else if(1000 > points && points > 500)
        {
            _status = "pretty good";
        }
        else if(1750 > points && points > 1000)
        {
            _status = "wow crazy";
        }
        else if(3000 > points && points > 1750)
        {
            _status = "absolutely insane";
        }
        else if(5000 > points && points > 3000)
        {
            _status = "I'm honestly suprised you made it here";
        }
        else if(7250 > points && points > 5000)
        {
            _status = "how are you here right now";
        }
        else if(10000 > points && points > 7250)
        {
            _status = "do you do anything other than work on goals";
        }
        else if(15000 > points && points > 10000)
        {
            _status = "you're cheating, but good job";
        }
        else if(points > 15000)
        {
            _status = "I can't be associated with you anymore";
        }
    }
    public string GetLevel()
    {
        //returns whatever status a user currently has
        return _status;
    }
}