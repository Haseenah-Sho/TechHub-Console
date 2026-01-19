using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Instructor : BaseEntity
    {
        public string Name {get; set;} = null!;
        public string Email {get; set;} = null!;
        public string PhoneNo {get; set;} = null!;
        public int LanguageId {get; set;}


        public Instructor (int id, string name, string email, string phoneNo, int langId) : base(id)
        {
            Name = name;
            Email = email;
            PhoneNo = phoneNo;
            LanguageId = langId;
        }

    }
}