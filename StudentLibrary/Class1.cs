  
namespace StudentLibrary
{
    public class Student
    {
        public string Name;           
        public string Department;   
        protected int RollNumber;    
        protected string Email;      
        private double GPA;           

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Dept: {Department}");
        }
    }
}
