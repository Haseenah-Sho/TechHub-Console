using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class BatchRepository : IBatchRepository
    {
        public void AddToDb(Batch batch)
        {
            TechHubContext.batches.Add(batch);
        }

        public bool CheckBatch(string name)
        {
            foreach (var batch in TechHubContext.batches)
            {
                if (batch.Name == name)
                {
                    return true;
                }
            }
            return false;
        }

        public int GenerateId()
        {
            return TechHubContext.batches.Count + 1;
        }

        public Batch? GetBatch(string batchName)
        {
            foreach (var batch in TechHubContext.batches)
            {
                if (batch.Name == batchName)
                {
                    return batch;
                }
            }
            return null;
        }

        public List<Batch> GetBatches()
        {
            return TechHubContext.batches;
        }
    }
}