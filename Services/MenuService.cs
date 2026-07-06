using System;
using StudentManagementSystem.Helpers;

namespace StudentManagementSystem.Services
{
    internal class MenuService
    {
        public void ShowMainMenu() 
        {

            Console.WriteLine("Hello, Welcome to Student Management System");
            Console.WriteLine("Choose a option: ");

            ConsoleHelper.Title(@"
                  ====================================
                        STUDENT MANAGEMENT SYSTEM
                  ====================================");

            ConsoleHelper.Warning(@"
                        1 - Add Student
                        2 - View Students
                        3 - Search Student By Id
                        4 - Search Student By Name
                        5 - Update Student
                        6 - Delete Student
                        7 - Sort Students
                        8 - Filter By Course
                        9 - Statistics
                        10 - Save
                        11 - Load
                        12 - Exit");

            ConsoleHelper.Title(@"
                  ====================================");
        }
    }
}
