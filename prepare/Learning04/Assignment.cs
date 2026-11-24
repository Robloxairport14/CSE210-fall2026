class Assignment
{
    public string _studentName = "";
    public string _topic = "";

    public Assignment(string human, string course)
    {
        _studentName = human;
        _topic = course;
    }

    public string GetSummary()
    {
        return _studentName +" - "+ _topic;
    }
    
    // public (string, string) SetSummary(string studentName, string topic )
    // {
    //     return (_studentName = studentName,  _topic = topic);
    // }
}