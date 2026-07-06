using System;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Services
{
    internal class InputService
    {
        private ValidationService validation = new ValidationService();

        public int GetStudentId()
        {
            int id;

            do
            {
                Console.Write("Enter Student ID: ");

                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    ConsoleHelper.Error("Student ID must be a number.");
                    Console.Write("Enter Student ID: ");
                }

                if (!validation.IsValidId(id))
                {
                    ConsoleHelper.Error("Student ID must be greater than 0.");
                }
            } 
            while (!validation.IsValidId(id));

            return id;
        }

        public string GetFirstName()
        {
            string name;

            do
            {
                Console.Write("Enter First Name: ");
                name = Console.ReadLine();

                if (!validation.IsValidName(name))
                    ConsoleHelper.Error("First Name is Invalid.");
            } 
            while (!validation.IsValidName(name));

            return name;
        }

        public string GetLastName()
        {
            string name;

            do
            {
                Console.Write("Enter Last Name: ");
                name = Console.ReadLine();

                if (!validation.IsValidName(name))
                    ConsoleHelper.Error("Last Name is Invalid.");
            } 
            while (!validation.IsValidName(name));

            return name;
        }

        public int GetAge()
        {
            int age;

            do
            {
                Console.Write("Enter Age: ");

                while (!int.TryParse(Console.ReadLine(), out age))
                {
                    ConsoleHelper.Error("Age must be a number.");
                    Console.Write("Enter Age: ");
                }

                if (!validation.IsValidAge(age))
                {
                    ConsoleHelper.Error("Age must be between 16 and 100.");
                }
            } 
            while (!validation.IsValidAge(age));

            return age;
        }

        public string GetGender()
        {
            string gender;

            do
            {
                Console.Write("Enter Gender (Male/Female): ");
                gender = Console.ReadLine();

                if (!validation.IsValidGender(gender))
                {
                    ConsoleHelper.Error("Please enter Male or Female.");
                }
            } 
            while (!validation.IsValidGender(gender));

            return char.ToUpper(gender[0]) + gender.Substring(1).ToLower();
        }

        public string GetCourse()
        {
            string course;

            do
            {
                Console.Write("Enter Course: ");
                course = Console.ReadLine();

                if (!validation.IsValidCourse(course))
                {
                    ConsoleHelper.Error("Course cannot be empty or contain numbers.");
                }
            } 
            while (!validation.IsValidCourse(course));

            return course;
        }

        public int GetSemester()
        {
            int semester;

            do
            {
                Console.Write("Enter Semester: ");

                while (!int.TryParse(Console.ReadLine(), out semester))
                {
                    ConsoleHelper.Error("Semester must be a number.");
                    Console.Write("Enter Semester (1-8): ");
                }

                if (!validation.IsValidSemester(semester))
                {
                    ConsoleHelper.Error("Semester must be between 1 and 8.");
                }
            } 
            while (!validation.IsValidSemester(semester));

            return semester;
        }

        public double GetGPA()
        {
            double gpa;

            do
            {
                Console.Write("Enter GPA (0-4): ");

                while (!double.TryParse(Console.ReadLine(), out gpa))
                {
                    ConsoleHelper.Error("GPA must be a number.");
                    Console.Write("Enter GPA (0-4): ");
                }

                if (!validation.IsValidGPA(gpa))
                {
                    ConsoleHelper.Error("GPA must be between 0 and 4.");
                }
            } 
            while (!validation.IsValidGPA(gpa));

            return gpa;
        }

        public string GetPhoneNumber()
        {
            string phone;

            do
            {
                Console.Write("Enter Phone Number: ");
                phone = Console.ReadLine();

                if (!validation.IsValidPhone(phone))
                {
                    ConsoleHelper.Error("Phone number must contain exactly 10 digits.");
                }
            } 
            while (!validation.IsValidPhone(phone));

            return phone;
        }

        public string GetEmail()
        {
            string email;

            do
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();

                if (!validation.IsValidEmail(email))
                {
                    ConsoleHelper.Error("Please enter a valid email address.");
                }
            }
            while (!validation.IsValidEmail(email));
            return email;
        }

        public Student GetStudentDetails()
        {
            return new Student
            {
                StudentId = GetStudentId(),
                FirstName = GetFirstName(),
                LastName = GetLastName(),
                Age = GetAge(),
                Gender = GetGender(),
                Course = GetCourse(),
                Semester = GetSemester(),
                GPA = GetGPA(),
                PhoneNumber = GetPhoneNumber(),
                Email = GetEmail()
            };
        }
    }
}
