using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Submission : BaseEntity
    {
        public int StudentId {get; set;}
        public int AssignmentId {get; set;}
        public string Solution {get; set;} = null!;

        public Submission (int id, int studentId, int assignmentId, string solution) : base(id)
        {
            StudentId = studentId;
            AssignmentId = assignmentId;
            Solution = solution;
        }
    }
}