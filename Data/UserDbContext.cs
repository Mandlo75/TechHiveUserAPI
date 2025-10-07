using Microsoft.EntityFrameworkCore;
using TechHiveUserAPI.Models;

namespace TechHiveUserAPI.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
