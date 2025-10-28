using Microsoft.AspNetCore.Mvc;
using midterm_project.Models;
using midterm_project.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace midterm_project.Controllers
{
    public class BugReportsController : Controller
    {
        private readonly IBugRepository _repo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public BugReportsController(IBugRepository repo, IWebHostEnvironment webHostEnvironment)
        {
            _repo = repo;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index() => View(_repo.GetAllBugs());

        public IActionResult Details(int id)
        {
            var bug = _repo.GetBug(id);
            if (bug == null) return NotFound();
            return View(bug);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Bug bug, IFormFile screenshot)
        {
            if (ModelState.IsValid)
            {
                if (screenshot != null && screenshot.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid() + "_" + screenshot.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        screenshot.CopyTo(fileStream);
                    }
                    bug.ScreenshotPath = "/uploads/" + uniqueFileName;
                }

                _repo.AddBug(bug);
                _repo.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(bug);
        }

        public IActionResult Edit(int id)
        {
            var bug = _repo.GetBug(id);
            if (bug == null) return NotFound();
            return View(bug);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Bug bug, IFormFile screenshot)
        {
            if (ModelState.IsValid)
            {
                if (screenshot != null && screenshot.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid() + "_" + screenshot.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        screenshot.CopyTo(fileStream);
                    }
                    bug.ScreenshotPath = "/uploads/" + uniqueFileName;
                }

                _repo.UpdateBug(bug);
                _repo.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(bug);
        }

        public IActionResult Delete(int id)
        {
            var bug = _repo.GetBug(id);
            if (bug == null) return NotFound();
            return View(bug);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repo.DeleteBug(id);
            _repo.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
