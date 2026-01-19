using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TechHub.Services.Implementation;
using TechHub.Services.Interfaces;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        public void MdStart()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Stack Mgt\n2. Batch Mgt\n3. Staff Mgt\n4. Logout");
            string option = Console.ReadLine();
            if (option == "1")
            {
                StackMgtMenu();   
            }
            else if (option == "2")
            {
                BatchMgtMenu();
            }
            else if (option == "3")
            {
                StaffMgtMenu();
            }
            else if (option == "4")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                MdStart();
            }
        }    
    }
}