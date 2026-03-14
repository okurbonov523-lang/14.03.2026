using System;

namespace day_2;

class Doctor
{
    private string fullName;
    private string speciality;
    private int experience;

    public Doctor() { }

    public Doctor(string name, string speciality)
    {
        fullName = name;
        this.speciality = speciality;
    }

    public Doctor(string name, string speciality, int experience)
    {
        fullName = name;
        this.speciality = speciality;
        this.experience = experience;
    }

    public string TreatPatient(string patienName)
    {
        return fullName + " " + speciality + "," + " лечит пациента по  имени " + patienName;
    }

    public string PerformMedicalExamination(string patientName)
    {
        return fullName + " проводить медицинское обследования для пациента по имени " + patientName;
    }

    public string PrescribeMedication(string patientName, string medication)
    {
        return fullName + " назначает " + medication + " пациенту по имени " + patientName;
    }

    public void SetExperience(int years)
    {
        experience = years;
    }

    public int GetExperience()
    {
        return experience;
    }

    public string GetName()
    {
        return fullName;
    }

    public string GetSpecialty()
    {
        return speciality;
    }
}