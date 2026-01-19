using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface IInstructorRepository
    {
        int GenerateId();
        bool CheckEmail(string email);
        void AddToDb(Instructor instructor);
        Instructor? GetInstructor(string email);
        List<Instructor> GetInstructors();
        
    }
}