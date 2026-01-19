using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class AssignmentService : IAssignmentService
    {
        IAssignmentRepository assignmentRepository = new AssignmentRepository();
        IInstructorRepository instructorRepository = new InstructorRepository();
        IUserRepository userRepository = new UserRepository();
        IStudentRepository studentRepository = new StudentRepository();
        public Assignment? CreateAssignment(int batchId, DateTime submissionDate, string assignmentQuestion)
        {
            var currentUser = userRepository.GetCurrentUser();
            var instructor = instructorRepository.GetInstructor(currentUser.Email);
            var assignmentId = assignmentRepository.GenerateId();
            Assignment assignment = new Assignment(assignmentId, instructor.Id, batchId, assignmentQuestion, submissionDate);
            assignmentRepository.AddToDb(assignment);
            return assignment;
        }

        public List<Assignment> GetBatchAssignment()
        {
            var user = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(user.Email);

            var assignments =  assignmentRepository.GetBatchAssignments(student.BatchId);
            return assignments;
        }
    }
}