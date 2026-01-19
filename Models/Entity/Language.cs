using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class Language : BaseEntity
    {
        public string Name {get; set;} = null!;

        public Language (int id, string name) : base(id)
        {
            Name = name;
        }
    }
}