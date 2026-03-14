// var t1 = new Teacher();
// t1.SetExperience(5);
// System.Console.WriteLine("Experience: "+t1.GetExperience());

// // kon-2

// var t2 = new Teacher("Ali", "math");
// System.Console.WriteLine(t2.Teach());

// // kon-3
// var t3 = new Teacher("ali" , "english" , 10);
// System.Console.WriteLine(t3.Teach());
// System.Console.WriteLine("Experience: "+t3.GetExperience());

// t3.SetExperience(20);
// System.Console.WriteLine("New experience: "+t3.GetExperience());


// Task-2

// using day_2;
// var s1 = new Student();
// s1.SetGrade(1);
// System.Console.WriteLine("Grade: "+s1.GetGrade());

// // 2
// var s2 = new Student("ALi", 17);
// s2.Study();
// s2.SetGrade(2);
// System.Console.WriteLine("Grade: "+ s2.GetGrade());

// // 3
// var s3 = new Student("ALi", 17, 5);
// s3.Study();
// System.Console.WriteLine("Grade: "+ s3.GetGrade());
// System.Console.WriteLine();

// // New
// s3.SetGrade(6);
// System.Console.WriteLine("New grade: "+s3.GetGrade());

// Task-3

using System.Diagnostics.CodeAnalysis;
using day_2;

// var d1 = new Doctor("Dr. Johnson" , "Cardiolog");
// d1.SetExperience(10);
// System.Console.WriteLine("Doctor's Name: "+d1.GetName());
// System.Console.WriteLine("Medical Speciality: "+d1.GetSpecialty());
// System.Console.WriteLine("Years of Experience: "+d1.GetExperience());

// System.Console.WriteLine(d1.TreatPatient("Emily Parker"));
// System.Console.WriteLine(d1.PerformMedicalExamination("Emily Parker"));
// System.Console.WriteLine(d1.PrescribeMedication("Emily Parker" , "James Brown"));

// Task-4

// var ac1 = new Actor("Robert Downey Jr.", 56, "Male");

// ac1.AddMovie("Iron Man");
// ac1.AddMovie("Avengers: Endgame");
// ac1.AddMovie("Sherlock Holmes");
// System.Console.WriteLine("Actors'S Name: "+ ac1.GetName());
// System.Console.WriteLine("Age: "+ ac1.GetAge());
// System.Console.WriteLine("Gender: "+ ac1.GetGender());
// System.Console.WriteLine("Movies Played by "+ac1.GetName()+ ";");
// List<string> movies = ac1.GetMoviesPlayed();
// foreach(var b in movies)
// {
//     System.Console.WriteLine(b);
// }


// ============== HomeTask ============

// var rect = new Rectangle();
// rect.Width = 5;
// rect.Height = 3;
// rect.Color = "Red";

// System.Console.WriteLine("Width: "+ rect.Width);
// System.Console.WriteLine("Height: "+ rect.Height);
// System.Console.WriteLine("Color: " + rect.Color);
// System.Console.WriteLine("Perimetr: " + rect.GetPerimetr());

// Task-2

// var user1 = new User();
// user1.FirstName = "Abdullo";
// user1.LastName = "Abduloevich";
// user1. UserName = "abdu123";
// user1.Password = "12345";
// user1.IsLoggedIn = false;

// user1.Login("abdu123", "12345");
// System.Console.WriteLine(user1.GetFullInfo());
// user1.Logout();
// System.Console.WriteLine(user1.GetFullInfo());

// Task-3

// var a1 = new Author("Yahyo", 17, "Tajik");
// a1.Introduce();
// System.Console.WriteLine("Name: " + a1.GetName());
// System.Console.WriteLine("Age: " + a1.GetAge());
// System.Console.WriteLine("Nationality: " + a1.GetNationality());
// a1.CelebrateBirthday();
// System.Console.WriteLine("New Age: " + a1.GetAge());


// Task-4

var country = new Country("Tajikistan", "Dushanbe", 9537645,"Tajik");
System.Console.WriteLine("Country Name: " +country.GetName());
System.Console.WriteLine("Capital: " + country.GetCapital());
System.Console.WriteLine("Population: " + country.GetPopulation());
System.Console.WriteLine("Official Language: " + country.GetOfficialLanguage());

