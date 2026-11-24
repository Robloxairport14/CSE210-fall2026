using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment Samuel = new Assignment("Samuel Bennett", "Multiplication");
        
        MathAssignment Roberto = new MathAssignment("Roberto Rodriguez", "7.3", "8-19");

        WritingAssignment Mary = new WritingAssignment("Mary Waters", "The Causes of World War II");

        Console.WriteLine(Samuel.GetSummary());
        Console.WriteLine();
        Console.WriteLine(Roberto.GetSummary());
        Console.WriteLine(Roberto.GetSummaryMA());
        Console.WriteLine();
        Console.WriteLine(Mary.GetSummary());
        Console.WriteLine(Mary.GetWritingInformation());       

    }
}