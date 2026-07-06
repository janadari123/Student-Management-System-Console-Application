using System;
using System.Collections.Generic;
using System.IO;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    internal class FileService
    {
        private readonly string filePath = Path.Combine("Data", "students.txt");
        
        public void Save(List<Student> students)
        {
            Directory.CreateDirectory("Data");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var s in students)
                {
                    writer.WriteLine($"{s.StudentId},{s.FirstName},{s.LastName},{s.Age},{s.Gender},{s.Course},{s.Semester},{s.GPA},{s.PhoneNumber},{s.Email}");
                }
            }

            ConsoleHelper.Success("Data saved successfully!");
        }

        public List<Student> Load()
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(filePath))
            {
                ConsoleHelper.Error("No saved file found.");
                return students;
            }

            foreach (var line in File.ReadAllLines(filePath))
            {
                var p = line.Split(',');

                students.Add(new Student
                {
                    StudentId = int.Parse(p[0]),
                    FirstName = p[1],
                    LastName = p[2],
                    Age = int.Parse(p[3]),
                    Gender = p[4],
                    Course = p[5],
                    Semester = int.Parse(p[6]),
                    GPA = double.Parse(p[7]),
                    PhoneNumber = p[8],
                    Email = p[9]
                });
            }

            return students;
        }
    }
}
