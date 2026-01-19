using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class SubmissionService : ISubmissionService
    {
        ISubmissionRepository submissionRepository = new SubmissionRepository();
        IUserRepository userRepository = new UserRepository();
        IStudentRepository studentRepository = new StudentRepository();
        public Submission? CreateSubmission(int assignmentId, string assignmentSolution)
        {
            var currentUser = userRepository.GetCurrentUser();
            var student = studentRepository.GetStudent(currentUser.Email);
            var submissionId = submissionRepository.GenerateId();
            Submission submission = new Submission(submissionId, student.Id, assignmentId, assignmentSolution);
            submissionRepository.AddToDb(submission);
            return submission;
        }

        public List<Submission> GetSubmissions()
        {
            return submissionRepository.GetSubmissions();
        }
    }
}