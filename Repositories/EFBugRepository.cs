using midterm_project.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace midterm_project.Repositories
{
    public class EFBugRepository : IBugRepository
    {
        private readonly BugDbContext _context;

        public EFBugRepository(BugDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Bug> GetAllBugs() => _context.Bugs.ToList();

        public Bug? GetBug(int id) => _context.Bugs.Find(id);

        public void AddBug(Bug bug) => _context.Bugs.Add(bug);

        public void UpdateBug(Bug bug) => _context.Bugs.Update(bug);

        public void DeleteBug(int id)
        {
            var bug = _context.Bugs.Find(id);
            if (bug != null) _context.Bugs.Remove(bug);
        }

        public void SaveChanges() => _context.SaveChanges();
    }
}