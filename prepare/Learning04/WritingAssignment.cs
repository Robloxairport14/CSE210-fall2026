using System.Runtime.InteropServices;

class WritingAssignment : Assignment
{
    string _title;

    public WritingAssignment(string human, string book) : base (human, "European History")
    {
        _title = book;
        _studentName = human;
    }

    public string GetWritingInformation()
    {
        return _title + " by " + _studentName;
    }
    
    // public void SetWritingInformation(string title, string studentName)
    // {
    //    _title = title;
    //    _studentName = studentName;
    // }
}