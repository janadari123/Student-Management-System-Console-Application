using System;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Helpers
{
    internal class ConsoleHelper
    {
        public static void Success(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Warning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Title(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message);
            Console.ResetColor();
        }


        public static void TableHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('-', 95));
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-5}{4,-8}{5,-10}{6,-8}{7,-6}",
                "ID", "First Name", "Last Name", "Age", "Course", "Semester", "GPA", "Grade");
            Console.WriteLine(new string('-', 95));
            Console.ResetColor();
        }

        public static void TableRow(Student s, string grade)
        {
            Console.WriteLine("{0,-5}{1,-15}{2,-15}{3,-5}{4,-8}{5,-10}{6,-8:F2}{7,-6}",
                s.StudentId,
                s.FirstName,
                s.LastName,
                s.Age,
                s.Course,
                s.Semester,
                s.GPA,
                grade);
        }

        public static void TableFooter()
        {
            Console.WriteLine(new string('-', 95));
        }

        public static void PressAnyKey()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
