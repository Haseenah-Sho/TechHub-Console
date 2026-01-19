using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface IBatchRepository
    {
        
        bool CheckBatch(string Name);
        public void AddToDb(Batch batch);
        int GenerateId();
        Batch? GetBatch(string batchName);
        List<Batch> GetBatches();
    }
}