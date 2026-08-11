using StudentLibrary;

public class ResearchStudent : Student
{
    public void ShowData()
    {
        Name = "Rashi";
        RollNumber = 101;
        Email = "shira@gla.edu";

        Console.WriteLine("Access through inheritance:");
        Console.WriteLine($"Name: {Name}, Roll: {RollNumber}, Email: {Email}");

        Student s = new Student();
        s.Name = "Ravi";

        Console.WriteLine("Access through object:");
        Console.WriteLine($"Name: {s.Name}");
    }
}
