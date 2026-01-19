using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface IInstructorService
    {
        Instructor? Register(string name, string email, string password, string phoneNo, int langId);
        Instructor? GetInstructor(string email);
        List<Instructor> GetInstructors();
    }
}