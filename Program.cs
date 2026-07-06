using System;
using StudentManagementSystem.Helpers;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            InputService inputService = new InputService();
            StudentService studentService = new StudentService();
            MenuService menuService = new MenuService();

            studentService.LoadStudents();

            while (!exit)
            {
                Console.Clear();

                menuService.ShowMainMenu();

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ConsoleHelper.Success("Add Student");
                        Student student = inputService.GetStudentDetails();
                        studentService.AddStudent(student);
                        break;

                    case "2":
                        ConsoleHelper.Success("=== View Students ===");
                        studentService.ViewStudents();
                        break;

                    case "3":
                        ConsoleHelper.Success("Search Student By Id");
                        studentService.SearchStudentById();
                        break;

                    case "4":
                        ConsoleHelper.Success("Search Student By Name");
                        studentService.SearchStudentByName();
                        break;

                    case "5":
                        ConsoleHelper.Success("Update Student details");
                        studentService.UpdateStudent();
                        break;

                    case "6":
                        ConsoleHelper.Success("Delete Student details");
                        studentService.DeleteStudent();
                        break;

                    case "7":
                        ConsoleHelper.Success("Sort Students");
                        studentService.SortStudents();
                        break;

                    case "8":
                        ConsoleHelper.Success("Filter By Course");
                        studentService.FilterByCourse();
                        break;

                    case "9":
                        ConsoleHelper.Success("Statistics");
                        studentService.ShowStatistics();
                        break;

                    case "10":
                        ConsoleHelper.Success("Save");
                        studentService.SaveStudents();
                        Console.ReadKey();
                        break;

                    case "11":
                        ConsoleHelper.Success("Load");
                        studentService.LoadAndDisplay();
                        break;

                    case "12":
                        ConsoleHelper.Success("Thank you for using Student Management System!");
                        exit = true;
                        break;

                    default:
                        ConsoleHelper.Error("Invalid choice!");
                        break;
                }
                if (!exit)
                {
                    ConsoleHelper.PressAnyKey();
                }
            }
        }
    }
}
