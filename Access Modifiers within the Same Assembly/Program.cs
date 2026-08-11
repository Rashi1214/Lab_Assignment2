using System;

namespace Lab1_AccessModifiers
{
    class Student
    { 
        public string Name;                   
        private int Age;                       
        protected string Department;           
        internal double CGPA;                  
        protected internal string College;     
        private protected string Address;      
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
            Console.WriteLine($"Inside Student class: {Name}, {Age}, {Department}, {CGPA}, {College}, {Address}");
        }
    }
     
   

    class Program
    {
        static void Main(string[] args)
        {
            Console.ReadLine();
        }
    }
}