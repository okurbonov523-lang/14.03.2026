class Teacher
{
    private string fullName;
    private string subject;
    private int experience;

    public Teacher()
    {

    }
    public Teacher(string name, string subject)
    {
        fullName = name;
        this.subject = subject;
    }

    public Teacher(string name, string subject, int experience)
    {
        fullName = name;
        this.subject = subject;
        this.experience = experience;
    }
    
    public string Teach()
    {
        return fullName + " is teaching " + subject;
    }

    public void SetExperience(int years)
    {
        experience = years;
    }
    public int GetExperience()
    {
        return experience;
    }
}