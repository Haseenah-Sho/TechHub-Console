using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface IStudentRepository
    {
        bool CheckEmail(string email);
        int GenerateId();
        void AddToDb(Student student);
        Student? GetStudent(string email);
    }
}