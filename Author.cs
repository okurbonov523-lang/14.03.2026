using System;

namespace day_2;

public class Author
{
private string name;
private int age;
private string nationalty;

public Author(){}

public Author(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    public Author(string name, int age, string nationalty)
    {
        this.name = name;
        this.age = age;
        this.nationalty = nationalty;
    }
    public string GetName()
    {
        return name;
    }
    public int GetAge()
    {
        return age;
    }
    public string GetNationality()
    {
        return nationalty;
    }

    public void Introduce()
    {
        System.Console.WriteLine($"My name is {name}. I am {age} years old. I am {nationalty}.");
    }

    public void CelebrateBirthday()
    {
        age = age+1;
        System.Console.WriteLine("Happy Birthday!!!" + age);
    }
}
