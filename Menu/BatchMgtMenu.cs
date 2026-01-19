using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Menu
{
    public partial class MainMenu
    {
        public void BatchMgtMenu()
        {
            Console.WriteLine(@"...WELCOME TO CODE LEARNERS HUB...");
            Console.WriteLine("Learn. Collaborate. Validate");
            Console.WriteLine("1. Create batch\n2. View batch details \n3. Go back");
            string option = Console.ReadLine();
            if (option == "1")
            {
                CreateBatchMenu();
                BatchMgtMenu();
            }
            else if (option == "2")
            {
                ViewBatchDetails();
                BatchMgtMenu();
            }
            else if (option == "3")
            {
                MdStart();
            }
            else
            {
                Console.WriteLine("Incorrect input");
                BatchMgtMenu();
            }
        }

        public void CreateBatchMenu()
        {
            Console.WriteLine("Enter batch name: ");
            string batchName = Console.ReadLine();
            Console.WriteLine("Enter batch resumption date: mm/dd/year");
            DateTime batchResumptionDate = DateTime.Parse(Console.ReadLine());

            var response = batchService.CreateBatch(batchName, batchResumptionDate);
            if (response == null)
            {
                Console.WriteLine("Batch creation unsuccessful");
            }
            else
            {
                Console.WriteLine("Batch creation successful");
            }
        }
        public void ViewBatchDetails()
        {
            Console.Write("Enter batch name: ");
            string batchName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(batchName))
            {
                Console.WriteLine("Enter a valid batch name");
                ViewBatchDetails();
            }       
            var response = batchService.GetBatch(batchName);
            if (response == null)
            {
                Console.WriteLine("Batch not found");
            }
            else
            {
                Console.WriteLine($"Batch :\t{response.Id}\t{response.Name}\t{response.ResumptionDate}");
            }
        }
        public void ViewAllBatches()
        {
            var batch = batchService.GetBatches();
            if (batch.Count == 0)
            {
                Console.WriteLine("Batch not available");
            }
            else
            {
                foreach (var item in batch)
                {
                    Console.WriteLine($"{item.Id}\t{item.Name}\t{item.ResumptionDate}");
                }
            }
        }
    }
}