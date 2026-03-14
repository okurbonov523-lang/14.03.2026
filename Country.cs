using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace day_2;

public class Country
{
    private string name;
    private string country;
    private string capital;
    private int population;
    private string officialLanguage;

    public Country(string name, string capital, int population, string oficialalnguage)
    {
        this.name = name;
        this.capital = capital;
        this.population = population;
        officialLanguage = oficialalnguage;
    }

    public string GetName()
    {
        return name;
    }

    public void SetCapital(string capital)
    {
        this.capital = capital;
    }
    public string GetCapital()
    {
        return capital;
    }
    public void SetPopulation(int population)
    {
        this.population = population;
    }
    public int GetPopulation()
    {
        return population;
    }
    public void SetOfficialLanguage(string language)
    {
        officialLanguage = language;
    }
    public string GetOfficialLanguage()
    {
        return officialLanguage;
    }
}
