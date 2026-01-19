using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Interfaces;

namespace TechHub.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        public void AddToDb(User user)
        {
            TechHubContext.users.Add(user);
        }

        public int GenerateId()
        {
            return TechHubContext.users.Count + 1;
        }

        public User? GetUser(string email)
        {
            foreach (var user in TechHubContext.users)
            {
                if (user.Email == email)
                {
                    return user;
                }
            }
            return null;
        }
        public void AddCurrentUserToDb(User user)
        {
            TechHubContext.currentLoggedInUser = user;
        }

        public User? GetCurrentUser()
        {
            return TechHubContext.currentLoggedInUser;
        }

    
    }
}