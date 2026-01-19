using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class AssignmentRepository : IAssignmentRepository
    {
        public void AddToDb(Assignment assignment)
        {
            TechHubContext.assignments.Add(assignment);
        }

        public bool CheckAssignment(int batchId)
        {
            foreach (var assignment in TechHubContext.assignments)
            {
                if (assignment.BatchId == batchId)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.assignments.Count + 1;
        }

        public Assignment? GetAssignment(int batchId)
        {
            foreach (var assignment in TechHubContext.assignments)
            {
                if (assignment.BatchId == batchId)
                {
                    return assignment;
                }
            }
            return null;
        }

        public List<Assignment> GetBatchAssignments(int batchId)
        {
            List<Assignment> assignments = new List<Assignment>();
            foreach (var item in TechHubContext.assignments)
            {
                if(item.BatchId == batchId)
                {
                    assignments.Add(item);
                }
            }
            return assignments;
        }
    }
}