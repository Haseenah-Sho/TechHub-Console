using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class StudentService : IStudentService
    {
        IStudentRepository studentRepository = new StudentRepository();
        IUserRepository userRepository = new UserRepository();
        IInstructorRepository instructorRepository = new InstructorRepository();

        public Student? Register( string email, string password,string name, string phoneNo, string address)
        {
            //try
            {
                
                var emailExist = studentRepository.CheckEmail(email);

                if (emailExist)
                {
                    return null;
                }
                var batchId = TechHubContext.batches[TechHubContext.batches.Count -1].Id;
                var studentId = studentRepository.GenerateId();
                Student student = new Student(studentId, name,email, phoneNo, batchId, address);
                var userId = userRepository.GenerateId();
                User user = new User(userId, email, password, "App_Student");
                
                studentRepository.AddToDb(student);
                userRepository.AddToDb(user);
                return student;
            }
            // catch(IndexOutOfRangeException ex)
            // {
            //     Console.WriteLine("create batch first");
            //     return null;
            // }
            // catch(Exception ex)
            // {
            //     Console.WriteLine(ex.Message);
            //     return null;
            // }
        } 
        
    }
    
}