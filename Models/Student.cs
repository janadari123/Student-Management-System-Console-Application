using System;

namespace StudentManagementSystem.Models
{
    internal class Student
    {
       public int StudentId { get; set; }

       public string FirstName { get; set; }

       public string LastName { get; set; }

       public int Age { get; set; }

       public string Gender { get; set; }

       public string Course { get; set; }

       public int Semester { get; set; }

       public double GPA { get; set; }

       public string PhoneNumber { get; set; }

       public string Email { get; set; }
     }
 }
