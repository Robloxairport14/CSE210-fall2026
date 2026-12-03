using System.Security.Cryptography.X509Certificates;

class ReflectionActivity : Activity
{
    int rounds;

    public ReflectionActivity(string name, string description, int duration, string prompt) : base ("name", "description", duration, "prompt")
    {
        Console.Clear();
        name = "Reflection Activity";
        description = "This activity will help you reflect on times in your life when you have shown strength and resilience.\n This will help you recognize the power you have and how you can use it in other aspects of your life.";
        duration = 60;
        Console.WriteLine(name);
        Console.WriteLine(description);
    }

    public void Run()
    {
        SetDuration();
        rounds = (GetDuration()/5);
        Console.WriteLine(PickPrompt1());
        Thread.Sleep(10000);
        Ref();
    }

    public void Ref ()
    {
        if(rounds != 0)
            {
            rounds -= 1;
            Console.Clear();
            Console.WriteLine(PickPrompt2());
            Console.Write("/");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("-");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("\\");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("|");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("/");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("-");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("\\");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Console.Write("|");
            Thread.Sleep(375);
            Console.Write("\b \b");
            Boomerang();
            }
            else
            {
                Console.WriteLine("done");
            }
    }
    public void Boomerang()
    {
        Ref();
    }
    
    
    
    public string PickPrompt1()
    {
        string[] sentences1 = {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless.",
        };
        int randomIndex = Random.Shared.Next(sentences1.Length);
        string pt1 = sentences1[randomIndex];
        return pt1;
    }

    public string PickPrompt2()
    {
        string[] sentences2 = {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?",
        };
        int randomIndex = Random.Shared.Next(sentences2.Length);
        string pt2 = sentences2[randomIndex];
        return pt2;
    }

    
}