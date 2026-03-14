using System;

namespace day_2;

public class Student
{
    string fullName;
    int age;
    int grade;

    public Student() { }

    public Student(string name, int age)
    {
        fullName = name;
        this.age = age;
    }

    public Student(string name, int age, int grade)
    {
        fullName = name;
        this.age = age;
        this.grade = grade;
    }

    public void Study()
    {
        System.Console.WriteLine($"{fullName} is teaching ");
    }

    public void SetGrade(int newGrade)
    {
        grade = newGrade;
    }

    public int GetGrade()
    {
        return grade;
    }
}
