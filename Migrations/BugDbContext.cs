using Microsoft.EntityFrameworkCore;
using midterm_project.Models;

namespace midterm_project.Repositories
{
    public class BugDbContext : DbContext
    {
        public BugDbContext(DbContextOptions<BugDbContext> options) : base(options)
        {
        }

        public DbSet<Bug> Bugs { get; set; }
    }
}