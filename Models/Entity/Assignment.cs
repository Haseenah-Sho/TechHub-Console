using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Assignment : BaseEntity
    {
        public int InstructorId {get; set;}
        public int BatchId {get; set;}
        public string Question{get; set;} = null!;
        public DateTime SubmissionDate {get; set;}

        public Assignment (int id, int instructorId, int batchId, string question, DateTime submissionDate) : base(id)
        {
            InstructorId = instructorId;
            BatchId = batchId;
            SubmissionDate = submissionDate;
            Question = question;
        }
    }
}