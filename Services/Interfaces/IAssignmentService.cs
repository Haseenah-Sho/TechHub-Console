using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface IAssignmentService
    {
        Assignment? CreateAssignment(int batchId, DateTime submissionDate, string assignmentQuestion);
        List<Assignment> GetBatchAssignment();
    }
}