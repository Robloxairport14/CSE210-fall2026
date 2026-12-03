using System;
class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity("name", "description", 5);
        ReflectionActivity reflection = new ReflectionActivity("name", "description", 5, "questions");
        ListingActivity listing = new ListingActivity("name", "description");
        int Answer;
        do
        {
            Console.Clear();
            Console.WriteLine("Menu Options");
            Console.WriteLine("1. Start breathing activity");
            Console.WriteLine("2. Start reflecting activity");
            Console.WriteLine("3. Start listing activity");
            Console.WriteLine("4. Quit");
            Console.Write("Select a choice from the menu: ");
            Answer = int.Parse(Console.ReadLine());
            if (Answer == 1) // 1 ? no response
            {
                Console.Clear();
                Console.WriteLine("Breathing Activity");
                Console.WriteLine("This activity will help you relax by walking your through breathing in and out slowly.\n Clear your mind and focus on your breathing.");
                breathing.Run();
            }
            else if (Answer == 2) // 10 ?'s no response
            {
                Console.Clear();
                Console.WriteLine("Reflection Activity");
                Console.WriteLine("This activity will help you reflect on times in your life when you have shown strength and resilience.\n This will help you recognize the power you have and how you can use it in other aspects of your life.");
                reflection.Run();
            }
            else if (Answer == 3) // 10 ?'s
            {
                Console.Clear();
                Console.WriteLine("Listing Activity");
                Console.WriteLine("This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area");
                listing.Run();
            }
            
            else if (Answer == 4)
            {
                Console.WriteLine("bye bye");
            }
            
            else
            {
                Console.WriteLine("Try again.");
            }
        }
        while (Answer == 1 || Answer == 2 || Answer == 3);


    }
}