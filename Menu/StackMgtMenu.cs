using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        public void StackMgtMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. To Create Stack\n2. View Stacks\n3. Exit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateStack();
                StackMgtMenu();
            }
            else if (option == "2")
            {
                ViewStacks();
                StackMgtMenu();
            }
            else if (option == "3")
            {
                MdStart();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                MdStart();
            }
        }
        public void ViewStacks()
        {
            var response = languageService.GetLanguages();
            foreach (var item in response)
            {
                Console.WriteLine($"{item.Id}\t{item.Name}");
            }
        }
        public void CreateStack()
        {
            Console.WriteLine("Enter Stack name: ");
            string stackName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(stackName))
            {
                Console.WriteLine("Enter a valid input");
                CreateStack();
            }
            var response = languageService.CreateLanguage(stackName);
            if (response == null)
            {
                Console.WriteLine("Stack registration unsuccessful!");
            }
            else
            {
                Console.WriteLine("Stack registration successful!");
            }
        }
    }
}