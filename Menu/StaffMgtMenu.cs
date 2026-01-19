using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        public void StaffMgtMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Register instructor\n2. View instructor details\n3. View all instructors\n4. Go Back\n5. Logout");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterInstructor();
                StaffMgtMenu();

            }
            else if (option == "2")
            {
                ViewInstructorDetails();
                StaffMgtMenu();

            }
            else if (option == "3")
            {
                ViewAllInstructors();
                StaffMgtMenu();

            }
            else if (option == "4")
            {
                MdStart();
            }
            else if (option == "5")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid input");
                Start();
            }
        }


        public void RegisterInstructor()
        {
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Enter a valid name");
                RegisterInstructor();
            }
            Console.Write("Enter Phone Number: ");
            string phoneNo = Console.ReadLine();
            var languages = languageService.GetLanguages();
            if(languages.Count == 0)
            {
                Console.WriteLine("No stack registered yet");
                StaffMgtMenu();
            }
            Console.WriteLine("Select Stack: ");
            foreach (var item in languages)
            {
                Console.WriteLine($" {item.Id} {item.Name}");   
            }

            int langId = int.Parse(Console.ReadLine());


            var response = instructorService.Register(email, password, name, phoneNo, langId);
            if (response == null)
            {
                Console.WriteLine("Registration failed");
            }
            else
            {
                Console.WriteLine("Instructor successfully registered");

            }
        }
        public void ViewInstructorDetails()
        {
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            var response = instructorService.GetInstructor(email);
            if (response == null)
            {
                Console.WriteLine("Instructor not found");
            }
            else
            {
                Console.WriteLine($"Instructor's detail: \nName: {response.Name}\nEmail: {response.Email}\nPhone number: {response.PhoneNo}");

            }
        }
        public void ViewAllInstructors()
        {
            var instructor = instructorService.GetInstructors();
            if (instructor.Count == 0)
            {
                Console.WriteLine("Instructors not found.");
            }
            else
            {
                foreach (var item in instructor)
                {
                    Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Email}\t{item.PhoneNo}");
                }
            }
        }


    }
}