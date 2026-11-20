using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

class Program
{
    //Starts program by creating a constant list of goals and a Level class
    static List<Goal> goals = [];
    static Level level;
    
    static void Main(string[] args)
    {
        //This is the basic main menu code
        int choice = 0;
        while (choice != 6)
        {
            //gets the point total based on the amount of points
            int total = 0;
            foreach (Goal goal in goals)
            {
                total += goal.GetTotalScore();
            }
            //recreates the level object to change the users current status
            level = new(total);
            Console.WriteLine($"Your current status is {level.GetLevel()}");
            Console.WriteLine($"You have {total} points.");
            Console.WriteLine();
            //Displays a list of options a user can choose from
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. Display currently loaded goals");
            Console.WriteLine("3. Check off a completed goal");
            Console.WriteLine("4. Load goals from a file");
            Console.WriteLine("5. Save a list of goals to a file");
            Console.WriteLine("6. Exit");
            Console.Write("What would you like to do: ");
            if (int.TryParse(Console.ReadLine(), out choice))
            {
                if (choice == 1)
                {
                    CreateGoal(); 
                }
                else if (choice == 2)
                {
                    GetGoals();
                }
                else if (choice == 3)
                {
                    CompleteGoal();
                }
                else if (choice == 4)
                {
                    LoadFromFiles();
                }
                else if (choice == 5)
                {
                    SaveToFile();
                }
            }
        }
    }
    static void CreateGoal()
    {
        //This method creates a goal object based on what type of child goal they want.
        int choice = 0;
        do
        {
            //Lets the user choose which goal they want
            Console.Clear();
            Console.WriteLine("1. Eternal goal");
            Console.WriteLine("2. Simple goal");
            Console.WriteLine("3. Checklist goal");
            Console.Write("What kind of goal do you want to create: ");
            if (int.TryParse(Console.ReadLine(), out choice))
            {
                if (choice == 1)
                {
                    //Gets the basic information for an eternal goal
                    Console.Write("What is the name of your goal: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a short description for your goal: ");
                    string description = Console.ReadLine();
                    int points = 0;
                    while (points <= 0)
                    {
                        Console.Write("How many points do you want it to be worth: ");
                        if (int.TryParse(Console.ReadLine(), out points))
                        {
                            goals.Add(new EternalGoal(name, description, points));
                        }                        
                    }
                }
                else if (choice == 2)
                {
                    //Gets the basic information for a simple goal
                    Console.Write("What is the name of your goal: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a short description for your goal: ");
                    string description = Console.ReadLine();
                    int points = 0;
                    while (points <= 0)
                    {
                        Console.Write("How many points do you want it to be worth: ");
                        if (int.TryParse(Console.ReadLine(), out points))
                        {
                            goals.Add(new SimpleGoal(name, description, points, false));
                        }
                    }

                }
                else if (choice == 3)
                {
                    //Gets the basic information for a list goal
                    Console.Write("What is the name of your goal: ");
                    string name = Console.ReadLine();
                    Console.Write("Write a short description for your goal: ");
                    string description = Console.ReadLine();
                    int points = 0;
                    while (points <= 0)
                    {
                        Console.Write("How many points do you want it to be worth: ");
                        if (int.TryParse(Console.ReadLine(), out points));
                    }
                    int bonusThreshold = 0;
                    while (bonusThreshold <= 0)
                    {
                        Console.Write("How many times does this goal need to be accomplished for a bonus: ");
                        if (int.TryParse(Console.ReadLine(), out bonusThreshold));
                    }
                    int bonusScore = 0;
                    while (bonusScore <= 0)
                    {
                        Console.Write("What is the bonus for accomplishing it that many times: ");
                        if (int.TryParse(Console.ReadLine(), out bonusScore));
                    }
                    goals.Add(new ListGoal(name, description, points, bonusThreshold, bonusScore, 0));

                }
            
            }
        } while (choice < 1 || choice > 3);
    }
    static void GetGoals()
    {
        //Iterates through the list of goals and displays each goal
        foreach (Goal goal in goals)
        {
            goal.Display();
        }
    }
    static void CompleteGoal()
    {
        //Gets the title of each goal and lets the user choose which one they want to complete.
        int choice = 0;
        while (choice == 0)
        {
            for (int i = 0; i < goals.Count; i++)
            {
                Console.WriteLine($"{i+1}: {goals[i].GetTitle()}");
            }
            Console.Write("Which goal did you complete: ");
            if (int.TryParse(Console.ReadLine(), out choice))
            {
                goals[choice - 1].CompleteGoal();
            }
        }
    }
    static void SaveToFile()
    {
        //Saves all of the currently loaded goals into a file of the users choice
        Console.Write("What is the name of the file: ");
        string fileName = Console.ReadLine();
        using (StreamWriter outputFile = new(fileName))
        {
            int total = 0;
            foreach (Goal goal in goals)
            {
                total += goal.GetTotalScore();
            }
            foreach (Goal goal in goals)
            {
                outputFile.WriteLine($"{goal}:{goal.PrintToSave()}");
            }
        }
    }
    static void LoadFromFiles()
    {
        //Gets a list of goals from a file of the users choice
        Console.Write("What is the name of the file: ");
        string fileName = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(fileName);
        goals.Clear();
        foreach (string line in lines)
        {
            string[] parts = line.Split(":");

            string goalType = parts[0];
            if (goalType == "EternalGoal")
            {
                string[] characters = parts[1].Split(",");
                goals.Add(new EternalGoal(characters[0], characters[1], int.Parse(characters[2]), int.Parse(characters[3])));
            }
            else if (goalType == "SimpleGoal")
            {
                string[] characters = parts[1].Split(",");
                goals.Add(new SimpleGoal(characters[0],characters[1],int.Parse(characters[2]),bool.Parse(characters[3])));
            }
            else if (goalType == "ListGoal")
            {
                string[] characters = parts[1].Split(",");
                goals.Add(new ListGoal(characters[0],characters[1],int.Parse(characters[2]),int.Parse(characters[4]),int.Parse(characters[3]),int.Parse(characters[5])));
            }
            else
            {
                Console.WriteLine("Invalid object type");
            }
        }
    }
}