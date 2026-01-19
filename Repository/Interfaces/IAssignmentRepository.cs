using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface IAssignmentRepository
    {
        bool CheckAssignment(int batchId);
        int GenerateId();
        Assignment? GetAssignment(int batchId);
        void AddToDb(Assignment assignment);
        List<Assignment> GetBatchAssignments(int batchId);
    }
}