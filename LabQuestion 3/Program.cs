using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabQuestion_3
{
    public class Student
    {
        public string Name;           
        protected int RollNumber;     
        internal string Department;  
        private double GPA;          

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Roll: {RollNumber}, Dept: {Department}");
        }
    }
    public class GraduateStudent : Student
    {
        public void ShowData()
        { 
            Name = "Surya";             
            RollNumber = 101;            
            Department = "Computer Science";  
                                             

            Console.WriteLine("Access through inheritance:");
            Console.WriteLine($"Name: {Name}, Roll: {RollNumber}, Dept: {Department}");
             
            Student s = new Student();
            s.Name = "Ravi";             
            s.Department = "Math";      
                                       
            Console.WriteLine("Access through object:");
            Console.WriteLine($"Name: {s.Name}, Dept: {s.Department}");
        }
    }

    // Add a simple entry point so the project can build as an executable
    public static class ProgramEntry
    {
        public static void Main(string[] args)
        {
            // Intentionally left empty. This project contains class examples only.
        }
    }

}
