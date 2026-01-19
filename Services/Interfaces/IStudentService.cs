using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface IStudentService
    {
        Student? Register(string email, string password, string name, string phoneNo, string address);
    }
}