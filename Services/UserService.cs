using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UserMangementApi.Models;

namespace UserMangementApi.Services
{
    public class UserService
    {
        private readonly List<User> _users = new();

        public List<User> GetAll()
        {
            return _users;
        }
        public User GetById(int id)=>
            _users.FirstOrDefault(u=>u.Id==id);

        public User Create (User user)
        { _users.Add(user);
            return user;
        }
        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }
    }
    }
