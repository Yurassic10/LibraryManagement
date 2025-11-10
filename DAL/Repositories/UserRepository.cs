using DAL.DbContext;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LibraryDbContext _context;
        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public User GetUserByUsername(string username) =>
            _context.Users.FirstOrDefault(u => u.Username == username);

        public void AddUser(User user)
        {
            _context.Users.Add(user);
        }

        public void Save() => _context.SaveChanges();
    }
}
