
using ContactManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.DAL.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<User> Users { get; set; }
    }
}
