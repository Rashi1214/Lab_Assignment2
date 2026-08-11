using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1_AccessModifiers
  
{
    class Student
    {
        // 1. Different Access Modifiers
        public string Name;                    
        private int Age;                      
        protected string Department;            
        internal double CGPA;                 
        protected internal string College;     
        private protected string Address;       

        // 2. Constructor to set values
        public Student(string name, int age, string dept, double cgpa, string college, string address)
        {
            Name = name;
            Age = age;
            Department = dept;
            CGPA = cgpa;
            College = college;
            Address = address;
        }
         
        public void Display()
        { 
            Console.WriteLine($"Public: {Name}");
            Console.WriteLine($"Private: {Age}");
            Console.WriteLine($"Protected: {Department}");
            Console.WriteLine($"Internal: {CGPA}");
            Console.WriteLine($"Protected Internal: {College}");
            Console.WriteLine($"Private Protected: {Address}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Shivam ", 55, "MCA", 7.55, "GLA University", "Mathura, UP");
             
            s1.Display();

            TestStudent.CheckAccess();

            Console.ReadLine();
        }

        class TestStudent
        {
            public static void CheckAccess()
            {
                Student s1 = new Student("Riya", 21, "IT", 9.1, "AKTU", "Agra, UP");

                Console.WriteLine("--- Accessing from another class in SAME ASSEMBLY ---");

                Console.WriteLine($"Public: {s1.Name}");
                Console.WriteLine($"Internal: {s1.CGPA}");
                Console.WriteLine($"Protected Internal: {s1.College}");
            }
        }

    }


}