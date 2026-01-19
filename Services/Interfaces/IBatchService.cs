using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Services.Interfaces
{
    public interface IBatchService
    {
        Batch? CreateBatch(string name, DateTime resumptionDate);
        Batch? GetBatch(string batchName);
        List<Batch> GetBatches();
        
    }
}