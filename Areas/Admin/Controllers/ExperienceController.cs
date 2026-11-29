using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ExperienceController : Controller
    {
        private readonly PortfolioContext _context;

        public ExperienceController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult ExperienceList()
        {
            var values = _context.Experiences.OrderByDescending(e => e.StartDate).ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateExperience()
        {
            return View(new Experience());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateExperience(Experience experience)
        {
            if (experience.EndDate != null && experience.EndDate < experience.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
            }
            if (!ModelState.IsValid)
            {
                return View(experience);
            }
            _context.Experiences.Add(experience);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Deneyim başarıyla eklendi.";
            return RedirectToAction("ExperienceList");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteExperience(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null)
            {
                return NotFound();
            }
            _context.Experiences.Remove(experience);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Deneyim başarıyla silindi.";
            return RedirectToAction("ExperienceList");
        }
        [HttpGet]
        public IActionResult UpdateExperience(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null)
            {
                return NotFound();
            }
            return View(experience);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateExperience(Experience experience)
        {
            if (experience.EndDate != null && experience.EndDate < experience.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
            }
            if (!ModelState.IsValid)
            {
                return View(experience);
            }
            var existingExperience = _context.Experiences.Find(experience.ExperienceId);
            if (existingExperience == null)
            {
                return NotFound();
            }
            existingExperience.Title = experience.Title;
            existingExperience.CompanyName = experience.CompanyName;
            existingExperience.CategoryName = experience.CategoryName;
            existingExperience.StartDate = experience.StartDate;
            existingExperience.EndDate = experience.EndDate;
            existingExperience.Description = experience.Description;
            existingExperience.IsActive = experience.IsActive;
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Deneyim başarıyla güncellendi.";
            return RedirectToAction("ExperienceList");
        }
    }
}