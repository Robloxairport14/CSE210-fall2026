class MathAssignment : Assignment
{
string _textbookSection = "";    
string _problems = "";

    public  MathAssignment(string human, string tbs, string prob) : base(human, "Fractions") 
    {
        _textbookSection = tbs;
        _problems = prob;
    }

public string GetSummaryMA()
    {
        return "Section " + _textbookSection  + " Problem " + _problems;
    }


// public void SetHomeworkList(string textbookSection, string problems)
// {
//     _textbookSection = textbookSection;
//     _problems = problems;
// }
}