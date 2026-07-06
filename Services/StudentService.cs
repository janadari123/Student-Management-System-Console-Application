using System;
using System.Collections.Generic;
using System.Linq;
using StudentManagementSystem.Models;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Services
{
    internal class StudentService
    {
        private List<Student> students = new List<Student>();
        private FileService fileService = new FileService();
        private InputService inputService = new InputService();
        private ValidationService validation = new ValidationService();

        private bool EmailExists(string email)
        {
            return students.Any(s =>
                s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        private bool PhoneExists(string phone)
        {
            return students.Any(s => s.PhoneNumber == phone);
        }

        private Student FindStudentById(int id)
        {
            foreach (Student student in students)
            {
                if (student.StudentId == id)
                {
                    return student;
                }
            }

            return null;
        }

        private string GetGrade(double gpa)
        {
            if (gpa >= 3.7)
                return "A";

            if (gpa >= 3.0)
                return "B";

            if (gpa >= 2.0)
                return "C";

            if (gpa >= 1.0)
                return "D";

            return "F";
        }

        private void DisplayStudent(Student student)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Student ID : {student.StudentId}");
            Console.WriteLine($"Name       : {student.FirstName} {student.LastName}");
            Console.WriteLine($"Age        : {student.Age}");
            Console.WriteLine($"Gender     : {student.Gender}");
            Console.WriteLine($"Course     : {student.Course}");
            Console.WriteLine($"Semester   : {student.Semester}");
            Console.WriteLine($"GPA        : {student.GPA}");
            Console.WriteLine($"Grade      : {GetGrade(student.GPA)}");
            Console.WriteLine($"Phone      : {student.PhoneNumber}");
            Console.WriteLine($"Email      : {student.Email}");
        }

        public void AddStudent(Student student)
        {
            Student existingStudent = FindStudentById(student.StudentId);

            if (existingStudent != null)
            {
                ConsoleHelper.Error("Student ID already exists.");
                return;
            }

            if (EmailExists(student.Email))
            {
                ConsoleHelper.Error("Email already exists.");
                return;
            }

            if (PhoneExists(student.PhoneNumber))
            {
                ConsoleHelper.Error("Phone number already exists.");
                return;
            }

            if (student == null)
            {
                ConsoleHelper.Error("Student cannot be added.");
                return;
            }

            students.Add(student);
            SaveStudents();
            ConsoleHelper.Success("Student added successfully!");
        }

        public void ViewStudents()
        {
            if (students.Count == 0)
            {
                ConsoleHelper.Error("No students found.");
                return;
            }

            ConsoleHelper.TableHeader();

            foreach (Student s in students)
            {
                ConsoleHelper.TableRow(s, GetGrade(s.GPA));
            }

            ConsoleHelper.TableFooter();
        }

        public void SearchStudentById()
        {
            int id;

            Console.Write("Enter Student ID: ");

            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                ConsoleHelper.Error("Invalid Student ID.");
                Console.Write("Enter Student ID: ");
            }

            Student foundStudent = FindStudentById(id);

            if (foundStudent == null)
            {
                ConsoleHelper.Error("Student not found.");
                return;
            }

            ConsoleHelper.TableHeader();
            ConsoleHelper.TableRow(foundStudent, GetGrade(foundStudent.GPA));
            ConsoleHelper.TableFooter();
        }

        public void SearchStudentByName()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine().ToLower();

            var result = students.Where(s =>
                s.FirstName.ToLower().Contains(name) ||
                s.LastName.ToLower().Contains(name));

            if (!result.Any())
            {
                ConsoleHelper.Error("No students found.");
                return;
            }

            ConsoleHelper.TableHeader();

            foreach (Student student in result)
            {
                ConsoleHelper.TableRow(student, GetGrade(student.GPA));
            }

            ConsoleHelper.TableFooter();
        }

        public void UpdateStudent()
        {
            Console.Write("Enter Student ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                ConsoleHelper.Error("Invalid Student ID.");
                return;
            }

            Student student = FindStudentById(id);

            if (student == null)
            {
                ConsoleHelper.Error("Student not found.");
                return;
            }

            Console.WriteLine("\nLeave blank to keep current value.\n");

            Console.Write($"First Name ({student.FirstName}): ");
            string firstName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(firstName))
            {
                while (!validation.IsValidName(firstName))
                {
                    ConsoleHelper.Error("Invalid First Name.");
                    Console.Write("First Name: ");
                    firstName = Console.ReadLine();
                }

                student.FirstName = firstName;
            }

            Console.Write($"Last Name ({student.LastName}): ");
            string lastName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                while (!validation.IsValidName(lastName))
                {
                    ConsoleHelper.Error("Invalid Last Name.");
                    Console.Write("Last Name: ");
                    lastName = Console.ReadLine();
                }

                student.LastName = lastName;
            }

            Console.Write($"Age ({student.Age}): ");
            string ageInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(ageInput))
            {
                int age;

                while (!int.TryParse(ageInput, out age) || !validation.IsValidAge(age))
                {
                    ConsoleHelper.Error("Age must be between 16 and 100.");
                    Console.Write("Age: ");
                    ageInput = Console.ReadLine();
                }

                student.Age = int.Parse(ageInput);
            }

            Console.Write($"Gender ({student.Gender}): ");
            string gender = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(gender))
            {
                while (!validation.IsValidGender(gender))
                {
                    ConsoleHelper.Error("Enter Male or Female.");
                    Console.Write("Gender: ");
                    gender = Console.ReadLine();
                }

                student.Gender = gender;
            }

            Console.Write($"Course ({student.Course}): ");
            string course = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(course))
            {
                while (!validation.IsValidCourse(course))
                {
                    ConsoleHelper.Error("Course cannot contain numbers.");
                    Console.Write("Course: ");
                    course = Console.ReadLine();
                }

                student.Course = course;
            }

            Console.Write($"Semester ({student.Semester}): ");
            string semesterInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(semesterInput))
            {
                int semester;

                while (!int.TryParse(semesterInput, out semester) ||
                       !validation.IsValidSemester(semester))
                {
                    ConsoleHelper.Error("Semester must be between 1 and 8.");
                    Console.Write("Semester: ");
                    semesterInput = Console.ReadLine();
                }

                student.Semester = int.Parse(semesterInput);
            }

            Console.Write($"GPA ({student.GPA}): ");
            string gpaInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(gpaInput))
            {
                double gpa;

                while (!double.TryParse(gpaInput, out gpa) ||
                       !validation.IsValidGPA(gpa))
                {
                    ConsoleHelper.Error("GPA must be between 0 and 4.");
                    Console.Write("GPA: ");
                    gpaInput = Console.ReadLine();
                }

                student.GPA = double.Parse(gpaInput);
            }

            Console.Write($"Phone ({student.PhoneNumber}): ");
            string phone = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(phone))
            {
                while (!validation.IsValidPhone(phone) ||
                       students.Any(s => s.PhoneNumber == phone && s.StudentId != student.StudentId))
                {
                    ConsoleHelper.Error("Invalid or duplicate phone number.");
                    Console.Write("Phone: ");
                    phone = Console.ReadLine();
                }

                student.PhoneNumber = phone;
            }

            Console.Write($"Email ({student.Email}): ");
            string email = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(email))
            {
                while (!validation.IsValidEmail(email) ||
                       students.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                       && s.StudentId != student.StudentId))
                {
                    ConsoleHelper.Error("Invalid or duplicate email.");
                    Console.Write("Email: ");
                    email = Console.ReadLine();
                }

                student.Email = email;
            }

            SaveStudents();
            ConsoleHelper.Success("Student updated successfully!");
        }

        public void DeleteStudent()
        {
            int id;

            Console.Write("Enter Student ID to delete: ");

            while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
            {
                ConsoleHelper.Error("Invalid Student ID.");
                Console.Write("Enter Student ID: ");
            }

            Student foundStudent = FindStudentById(id);

            if (foundStudent == null)
            {
                ConsoleHelper.Error("Student not found.");
                return;
            }

            Console.Write("Are you sure you want to delete this student? (Y/N): ");
            string answer = Console.ReadLine();

            if (answer.ToUpper() == "Y")
            {
                students.Remove(foundStudent);
                SaveStudents();
                ConsoleHelper.Success("Student deleted successfully!");
            }
            else
            {
                ConsoleHelper.Error("Delete cancelled.");
            }
        }

        public void SortStudents()
        {
            if (students.Count == 0)
            {
                ConsoleHelper.Error("No students to sort.");
                return;
            }

            Console.WriteLine("Sort Students by:");
            Console.WriteLine("1 - Name (A-Z)");
            Console.WriteLine("2 - GPA (High to Low)");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                students = students.OrderBy(s => s.FirstName).ToList();
                ConsoleHelper.Success("Sorted by Name (A-Z)");
            }
            else if (choice == "2")
            {
                students = students.OrderByDescending(s => s.GPA).ToList();
                ConsoleHelper.Success("Sorted by GPA (High to Low)");
            }
            else
            {
                ConsoleHelper.Error("Invalid choice.");
                return;
            }

            Console.WriteLine();
            ConsoleHelper.Title("SORTED STUDENTS");

            ConsoleHelper.TableHeader();

            foreach (var s in students)
            {
                ConsoleHelper.TableRow(s, GetGrade(s.GPA));
            }

            ConsoleHelper.TableFooter();
        }

        public void ShowStatistics()
        {
            if (students.Count == 0)
            {
                ConsoleHelper.Error("No students found.");
                return;
            }

            int total = students.Count;
            int males = students.Count(s => s.Gender == "Male");
            int females = students.Count(s => s.Gender == "Female");

            double avgGPA = students.Average(s => s.GPA);
            double maxGPA = students.Max(s => s.GPA);
            double minGPA = students.Min(s => s.GPA);

            var topStudent = students.OrderByDescending(s => s.GPA).First();

            ConsoleHelper.Title("====================================");
            ConsoleHelper.Title("        STUDENT STATISTICS");
            ConsoleHelper.Title("====================================");

            ConsoleHelper.Warning($"Total Students : {total}");
            Console.WriteLine($"Male Students  : {males}");
            Console.WriteLine($"Female Students: {females}");

            Console.WriteLine();

            ConsoleHelper.Success("ACADEMIC PERFORMANCE");
            Console.WriteLine($"Average GPA : {avgGPA:F2}");
            Console.WriteLine($"Highest GPA : {maxGPA:F2}");
            Console.WriteLine($"Lowest GPA  : {minGPA:F2}");

            Console.WriteLine();

            ConsoleHelper.Success("TOP STUDENT");
            Console.WriteLine($"Name : {topStudent.FirstName} {topStudent.LastName}");
            Console.WriteLine($"GPA  : {topStudent.GPA:F2}");
            Console.WriteLine($"Grade: {GetGrade(topStudent.GPA)}");

            Console.WriteLine();
            ConsoleHelper.Title("====================================");
        }

        public void FilterByCourse()
        {
            Console.Write("Enter Course: ");
            string course = Console.ReadLine();

            var result = students.Where(s =>
                s.Course.Equals(course, StringComparison.OrdinalIgnoreCase));

            if (!result.Any())
            {
                ConsoleHelper.Error("No students found.");
                return;
            }

            ConsoleHelper.TableHeader();

            foreach (Student student in result)
            {
                ConsoleHelper.TableRow(student, GetGrade(student.GPA));
            }

            ConsoleHelper.TableFooter();
        }

        public void SaveStudents()
        {
            fileService.Save(students);
        }

        public void LoadAndDisplay()
        {
            LoadStudents();
            ViewStudents();
        }

        public void LoadStudents()
        {
            students = fileService.Load();
            ConsoleHelper.Success("Data loaded successfully!");
        }
    }
}
