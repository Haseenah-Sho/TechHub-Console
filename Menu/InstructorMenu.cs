using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Services.Implementation;
using TechHub.Services.Interfaces;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        IAssignmentService assignmentService = new AssignmentService();
        ISubmissionService submissionService = new SubmissionService();
        public void InstructorStart()
        {
            Console.WriteLine("...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Create assignment\n2. View student submission\n3. Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateAssignmentMenu();
                InstructorStart();
            }
            else if (option == "2")
            {
                ViewAllStudentSubmission();
                InstructorStart();
            }
            else if (option == "3")
            {
                Start();
            }
            else
            {
                Console.WriteLine("Invalid option");
                InstructorStart();
            }
        }
        public void CreateAssignmentMenu()
        {
            System.Console.WriteLine("Select batch:");
            var batches = batchService.GetBatches();
            foreach (var item in batches)
            {
                Console.WriteLine($" {item.Id} {item.Name}");
            }
            int batchId = int.Parse(Console.ReadLine());
            Console.Write("Enter submission date: mm/dd/year ");
            DateTime submissionDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter question: ");
            string assignmentQuestion = Console.ReadLine();

            var response = assignmentService.CreateAssignment(batchId, submissionDate, assignmentQuestion);
            if (response == null)
            {
                Console.WriteLine("Assignment already exist");
            }
            else
            {
                Console.WriteLine("Assignment created successfully");
            }
        }
        public void ViewAllStudentSubmission()
        {
            Console.WriteLine("Enter assignment id: ");
            int assignmentId = int.Parse(Console.ReadLine());
            var submission = submissionService.GetSubmissions();
            if (submission.Count == 0)
            {
                Console.WriteLine("Submissions not available");
            }
            else
            {
                foreach (var item in submission)
                {
                    Console.WriteLine($"{item.AssignmentId}\n{item.StudentId}\n{item.Solution}");
                }
            }
        }
    }
}