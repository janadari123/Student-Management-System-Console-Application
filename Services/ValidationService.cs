using System;
using System.Linq;

namespace StudentManagementSystem.Services
{
    internal class ValidationService
    {
        public bool IsValidId(int id) => id > 0;

        public bool IsValidName(String name)
        {
            return !string.IsNullOrWhiteSpace(name)
                && name.All(char.IsLetter);
        }

        public bool IsValidAge(int age) 
        {
            return age >= 16 && age <= 100;
        }

        public bool IsValidGender(String gender) 
        {
            gender = gender.ToLower();
            return gender == "male" || gender == "female";
        }

        public bool IsValidCourse(string course)
        {
            return !string.IsNullOrWhiteSpace(course)
                   && course.All(c => char.IsLetter(c) || c == ' ');
        }

        public bool IsValidSemester(int semester)
        {
            return semester >= 1 && semester <= 8;
        }

        public bool IsValidGPA(double gpa)
        {
            return gpa >= 0 && gpa <= 4;
        }

        public bool IsValidPhone(string phone)
        {
            return phone.Length == 10 && phone.All(char.IsDigit);
        }

        public bool IsValidEmail(string email) 
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }

            catch 
            { 
                return false;
            }
        }

    }
}
