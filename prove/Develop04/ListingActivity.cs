class ListingActivity : Activity
{
    private List<string> _input;
    int rounds;
    public ListingActivity(string name, string description) : base ("name", "description", 0, "0")
    {
        name = "Listing Activity";
        description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
        _input = new List<string>();
    }

    public void Run()
    {
        SetDuration();
        rounds = (GetDuration());
        Console.WriteLine(PickPrompt());
        Thread.Sleep(5000);
        Run2();
    }

    public void Run2()
    {
        if(rounds != 0)
            {
            SetInput();
            Console.WriteLine($"You listed {GetInput().Count} items.");
        Thread.Sleep(10000);
            }
        else
        {
            Console.WriteLine("done");
        }
    }



    public List<string> GetInput()
    {
        return _input;
    }


    public void SetInput()
    {
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(rounds);
        while (DateTime.Now < endTime)
        {
        _input.Add(Console.ReadLine());
        }
    }

        public string PickPrompt()
    {
        string[] sentences = {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",
        };
        int randomIndex = Random.Shared.Next(sentences.Length);
        string pt = sentences[randomIndex];
        return pt;
    }

}