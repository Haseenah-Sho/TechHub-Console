using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Student : BaseEntity
    {
        public string Name {get; set;} = null!;
        public string Email {get; set;} = null!;
        public string PhoneNo {get; set;} = null!;
        public int BatchId {get; set;} 
        public string Address {get; set;} = null!;

        public Student (int id, string name, string email, string phoneNo, int batchId, string address) : base(id)
        {
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            BatchId = batchId;
            Address = address;
        }
    }
}