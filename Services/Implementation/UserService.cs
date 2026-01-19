using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechHub.Context;
using TechHub.Models.Entity;
using TechHub.Repository.Implementation;
using TechHub.Repository.Interfaces;
using TechHub.Services.Interfaces;

namespace TechHub.Services.Implementation
{
    public class UserService : IUserService
    {
        IUserRepository userRepository = new UserRepository();
        public User? Login(string email, string password)
        {
            var user = userRepository.GetUser(email);
            if (user == null)
            {
                return null;
            }
            if (user.Password != password)
            {
                return null;
            }
            userRepository.AddCurrentUserToDb(user);
            return user;
        }
    }
}