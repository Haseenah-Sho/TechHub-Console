using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class SubmissionRepository : ISubmissionRepository
    {
        public void AddToDb(Submission submission)
        {
            TechHubContext.submissions.Add(submission);
        }

        public bool CheckSubmission(int studentId)
        {
            foreach (var submission in TechHubContext.submissions)
            {
                if (submission.StudentId == studentId)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.submissions.Count + 1;
        }

        public List<Submission> GetSubmissions()
        {
            return TechHubContext.submissions;
        }
    }
}