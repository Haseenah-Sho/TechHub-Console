using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Models.Entity;

namespace TechHub.Repository.Interfaces
{
    public interface IUserRepository
    {
        int GenerateId();
        void AddToDb(User user);
        User? GetUser(string email);
        void AddCurrentUserToDb(User user);
        User? GetCurrentUser();
    }
}