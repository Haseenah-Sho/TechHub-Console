using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using TechHub.Models.Entity;
using TechHub.Services.Implementation;
using TechHub.Services.Interfaces;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        IUserService userService = new UserService();
        IInstructorService instructorService = new InstructorService();
        ILanguageService languageService = new LanguageService();
        IStudentService studentService = new StudentService();
        IBatchService batchService = new BatchService();
        public void Start()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("Select: \n 1. To Register\n 2. To Login\n 3. Quit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                RegisterMenu();
                Start();
            }
            else if (option == "2")
            {
                LoginMenu();
                Start();
            }
            else if (option == "3")
            {
                Console.WriteLine("Quit");
            }
            else
            {
                Console.WriteLine("Invalid Selection");
            }
        }
        public void LoginMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            Console.Write("Enter password: ");
            string password = Console.ReadLine();
            var response = userService.Login(email, password);
            if (response == null)
            {
                Console.WriteLine("Incorrect login details");
                Start();
            }
            else 
            {
                Console.WriteLine("Login Successful!");
                if (response.Role == "App_MD")
                {
                    MdStart();   
                }
                else if (response.Role == "App_Student")
                {
                    StudentStart();
                }
                else if (response.Role == "App_Instructor")
                {
                    InstructorStart();
                }
            }

        }

        public void RegisterMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Enter a valid name");
                RegisterMenu();
            }
            Console.Write("Enter Phone Number: ");
            string phoneNo = Console.ReadLine();
            if (phoneNo.Length != 11)
            {
                Console.WriteLine("Invalid phone number! (phone number must be up to 11 digits)");
                RegisterMenu();
            }
            Console.Write("Enter Address: ");
            string address = Console.ReadLine();

            var response = studentService.Register(email, password, name, phoneNo, address);
            if (response == null)
            {
                Console.WriteLine("Email already exist");
            }
            else
            {
                Console.WriteLine("Registration Successful");
            }
        }
    }
}