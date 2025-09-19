using CommDating.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CommDating.DATA
{
    public class CommDatingDbContext : DbContext
    {
        public CommDatingDbContext(DbContextOptions<CommDatingDbContext> options) 
            : base(options)
        {
        }
      
        public DbSet<User> Users { get { return Set<User>(); } }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        }
    }
}
    
