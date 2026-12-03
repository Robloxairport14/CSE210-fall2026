class Activity
{
    private string _name;
    private string _description;
    private int _duration;
    private string _prompt;

    public Activity(string name, string description, int duration, string prompt)
    {
        _name = name;
        _description = description;
        _duration = duration;
        _prompt = prompt;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void SetDuration()
    {
        Thread.Sleep(5000);
        Console.Write("How long would you like to do this activity for? :");
        _duration = int.Parse(Console.ReadLine());
    }
    
}