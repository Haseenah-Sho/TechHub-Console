using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface ISubmissionRepository
    {
        bool CheckSubmission(int studentId);
        int GenerateId();
        List<Submission> GetSubmissions();
        void AddToDb(Submission submission);
    }
}