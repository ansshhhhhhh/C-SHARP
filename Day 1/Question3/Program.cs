using System;

using CollegeStudent = College.StudentInfo.Student;
using SchoolStudent = School.StudentInfo.Student;

namespace College.StudentInfo
{
    public class Student
    {
        public void ShowDetails()
        {
            Console.WriteLine("This is College.StudentInfo.Student class.");
        }
    }
}

namespace School.StudentInfo
{
    public class Student
    {
        public void ShowDetails()
        {
            Console.WriteLine("This is School.StudentInfo.Student class.");
        }
    }
}

class Program
{
    static void Main()
    {
        
        CollegeStudent collegeStudent = new CollegeStudent();
        SchoolStudent schoolStudent = new SchoolStudent();

        collegeStudent.ShowDetails();
        schoolStudent.ShowDetails();
    }
}
