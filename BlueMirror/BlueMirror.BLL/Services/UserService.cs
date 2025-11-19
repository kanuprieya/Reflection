using Microsoft.EntityFrameworkCore;
using Reflection.DAL;
using Reflection.Models.Entities;

namespace Reflection.BLL.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

      

    }
}
