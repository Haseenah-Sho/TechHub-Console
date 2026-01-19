using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class StudentRepository : IStudentRepository
    {
        public void AddToDb(Student student)
        {
            TechHubContext.students.Add(student);
        }

        public bool CheckEmail(string email)
        {
            foreach (var student in TechHubContext.students)
            {
                if (student.Email == email)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.students.Count + 1;
        }

        public Student? GetStudent(string email)
        {
            foreach (var student in TechHubContext.students)
            {
                if (student.Email == email)
                {
                    return student;
                }
            }
            return null;
        }
    }
}