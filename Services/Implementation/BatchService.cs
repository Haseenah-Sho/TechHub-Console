using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class BatchService : IBatchService
    {
        IBatchRepository batchRepository = new BatchRepository();
        public Batch? CreateBatch(string name, DateTime resumptionDate)
        {
            var batchExist = batchRepository.CheckBatch(name);
            if (batchExist)
            {
                return null;
            }
            var batchId = batchRepository.GenerateId();
            Batch batch = new Batch(batchId, name, resumptionDate);
            batchRepository.AddToDb(batch);
            return batch;
        }

        public Batch? GetBatch(string batchName)
        {
            return batchRepository.GetBatch(batchName);
        }

        public List<Batch> GetBatches()
        {
            return batchRepository.GetBatches();
        }
    }
}