using System;

namespace day_2;

public class Actor
{
    private string fullName;
    private int age;
    private string gender;
    private List<string> moviesPlayed;

    public Actor()
    {
        moviesPlayed = new List<string>();
    }

    public Actor(string name, int age, string gender)
    {
        fullName = name;
        this.age = age;
        this.gender = gender;
        moviesPlayed = new List<string>();
    }

    public void AddMovie(string movieTitle)
    {
        moviesPlayed.Add(movieTitle);
    }

    public List<string> GetMoviesPlayed()
    {
        return moviesPlayed;
    }

    public void SetAge(int age)
    {
        this.age = age;
    }

    public int GetAge()
    {
        return age;
    }
    public void SetGender(string gender)
    {
        this.gender = gender;
    }
    public string GetGender()
    {
        return gender;
    }

    public string GetName()
    {
        return fullName;
    }


}
