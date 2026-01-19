using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class InstructorService : IInstructorService
    {
        IInstructorRepository instructorRepository = new InstructorRepository();
        IUserRepository userRepository = new UserRepository();

        public Instructor? GetInstructor(string email)
        {
            return instructorRepository.GetInstructor(email);
        }

        public List<Instructor> GetInstructors()
        {
            return instructorRepository.GetInstructors();
        }

        public Instructor? Register(string email, string password, string name, string phoneNo, int langId)
        {
            var emailExist = instructorRepository.CheckEmail(email);
            if (emailExist)
            {
                return null;
            }
            var userId = userRepository.GenerateId();
            var user = new User(userId, email, password,"app_Instructor");
            var instructorId = instructorRepository.GenerateId();
            var instructor = new Instructor(instructorId, name, email, phoneNo,langId);
            
            instructorRepository.AddToDb(instructor);
            userRepository.AddToDb(user);
            return instructor;
        }
    }
}