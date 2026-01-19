using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Implementation;
using TechHub.Services.Interfaces;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        //ISubmissionService submissionService = new SubmissionService();
        public void StudentStart()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. View assignment\n2. Submit assignment\n3. Exit");
            string option = Console.ReadLine();
            if (option == "1")
            {
                ViewAssignmentMenu();
                StudentStart();
            }
            else if (option == "2")
            {
                SubmitAssignmentMenu();
                StudentStart();
            }
            else if (option == "3")
            {
                StudentStart();
                Start();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                StudentStart();
            }
        }
        public void ViewAssignmentMenu()
        {
            var response = assignmentService.GetBatchAssignment();
            if (response.Count == 0)
            {
                Console.WriteLine("Assignment not available");
            }
            else
            {
                foreach (var item in response)
                {
                    Console.WriteLine($"{item.Id} : {item.Question}");   
                }
            }
        }
        public void SubmitAssignmentMenu()
        {
            Console.Write("Enter assignment id: ");
            int assignmentId = int.Parse(Console.ReadLine());
            Console.Write("Enter assignment solution: ");
            string assignmentSolution = Console.ReadLine();

            var response = submissionService.CreateSubmission(assignmentId, assignmentSolution);
            if (response == null)
            {
                Console.WriteLine("You haven't submitted");
            }
            else
            {
                Console.WriteLine($"{response.StudentId} : {response.AssignmentId} : {response.Solution}");
            }
        }
    }
}