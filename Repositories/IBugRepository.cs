using midterm_project.Models;
using System.Collections.Generic;

namespace midterm_project.Repositories
{
    public interface IBugRepository
    {
        IEnumerable<Bug> GetAllBugs();
        Bug? GetBug(int id);
        void AddBug(Bug bug);
        void UpdateBug(Bug bug);
        void DeleteBug(int id);
        void SaveChanges();
    }
}