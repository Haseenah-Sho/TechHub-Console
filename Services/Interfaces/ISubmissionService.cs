using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface ISubmissionService
    {
        Submission? CreateSubmission(int assignmentId, string assignmentSolution);
        List<Submission> GetSubmissions();
    }
}