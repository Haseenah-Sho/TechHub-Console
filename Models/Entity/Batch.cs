using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Batch : BaseEntity
    {
        public string Name {get; set;} = null!;
        public DateTime ResumptionDate {get; set;}

        public Batch (int id, string name, DateTime resumptionDate) : base(id)
        {
            Name = name;
            ResumptionDate = resumptionDate;
        }
    }
}