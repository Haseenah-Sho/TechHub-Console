using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Context
{
    public class TechHubContext
    {
        public static List<User> users = new List<User>()
        {
            new User (1, "admin@gmail.com", "1234", "App_MD")
        };
        public static List<Assignment> assignments = new List<Assignment>();
        public static List<Batch> batches = new List<Batch>()
        {
            new Batch(1, "batch 1", DateTime.Parse("11/01/2025"))
        };
        public static List<Instructor> instructors = new List<Instructor>();
        public static List<Language> languages = new List<Language>();
        public static List<Student> students = new List<Student>();
        public static List<Submission> submissions = new List<Submission>();

        public static Instructor? currentLoggedInInstructor = null;
        public static User? currentLoggedInUser = null;
    }
}