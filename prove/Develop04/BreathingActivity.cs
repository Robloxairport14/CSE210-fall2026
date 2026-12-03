class BreathingActivity : Activity
{
    int rounds;
    public BreathingActivity(string name, string description, int duration) : base ("name", "description", duration, "0")
    {
        Console.Clear();
        name = "Breathing Activity";
        description = "This activity will help you relax by walking your through breathing in and out slowly.\n Clear your mind and focus on your breathing.";
        Console.WriteLine(name);
        Console.WriteLine(description);
    }
    
    public void Run()
    {
        SetDuration();
        rounds = (GetDuration()/5);
        BreathIn();
    }

    public void BreathIn()
    {
        if(rounds != 0)
        {
        rounds -= 1;
        Console.Clear();
        Console.WriteLine("Breathe In");
        Console.Write("/");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("-");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("\\");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("|");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("/");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("-");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("\\");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("|");        
        BreathOut();
        }
        else
        {
            Console.WriteLine("done");
        }
    }
    public void BreathOut()
    {
        Console.WriteLine("Breathe Out");
        Console.Write("/");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("-");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("\\");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("|");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("/");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("-");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("\\");
        Thread.Sleep(625);
        Console.Write("\b \b");
        Console.Write("|"); 
        Thread.Sleep(625);
        BreathIn();
    }

}