using InstructorSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InstructorSystem.Data
{
    public class InstructorDbContext : DbContext
    {
        public InstructorDbContext(DbContextOptions<InstructorDbContext> options)
            : base(options)
        {
        }

        public DbSet<Instructor> Instructors => Set<Instructor>();
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    }
}
