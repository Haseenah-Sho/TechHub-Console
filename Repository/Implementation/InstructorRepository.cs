using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class InstructorRepository : IInstructorRepository
    {
        public void AddCurrentInstructorToDb(Instructor instructor)
        {
            TechHubContext.currentLoggedInInstructor = instructor;
        }

        public void AddToDb(Instructor instructor)
        {
            TechHubContext.instructors.Add(instructor);
        }

        public bool CheckEmail(string email)
        {
            foreach (var instructor in TechHubContext.instructors)
            {
                if (instructor.Email == email)
                {
                    return true;
                }
            }
            return false;

            
        }

        public int GenerateId()
        {
            return TechHubContext.instructors.Count + 1;
        }

        public Instructor? GetCurrentInstructor()
        {
            return TechHubContext.currentLoggedInInstructor;
        }

        public Instructor? GetInstructor(string email)
        {
            foreach (var instructor in TechHubContext.instructors)
            {
                if (instructor.Email == email)
                {
                    return instructor;
                }
            }
            return null;
        }

        public List<Instructor> GetInstructors()
        {
            return TechHubContext.instructors;
        }
    }
}

