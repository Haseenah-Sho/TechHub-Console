using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TechHub.Models.Entity
{
    public class User : BaseEntity
    {
        public string Email {get; set;} = null!;
        public string Password {get; set;} = null!;
        public string Role {get; set;} = null!;

        public User (int id, string email, string password, string role) : base(id)
        {
            Email = email;
            Password = password;
            Role = role;
        }
    }
}