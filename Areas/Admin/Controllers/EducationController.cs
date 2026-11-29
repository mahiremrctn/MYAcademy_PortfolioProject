using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EducationController : Controller
    {
        private readonly PortfolioContext _context;
        public EducationController(PortfolioContext context)
        {
            _context = context;
        }
        public IActionResult EducationList()
        {
            var values = _context.Educations.OrderByDescending(e => e.StartDate).ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateEducation()
        {
            return View(new Education());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEducation(Education education)
        {
            if (education.EndDate != null && education.EndDate < education.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
            }
            if (!ModelState.IsValid)
            {
                return View(education);
            }
            _context.Educations.Add(education);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Eğitim bilgisi başarıyla eklendi.";
            return RedirectToAction("EducationList");
        }

        [HttpGet]
        public IActionResult UpdateEducation(int id)
        {
            var education = _context.Educations.Find(id);
            if (education == null)
            {
                return NotFound();
            }
            return View(education);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateEducation(Education education)
        {
            if (education.EndDate != null && education.EndDate < education.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi, başlangıç tarihinden önce olamaz.");
            }
            if (!ModelState.IsValid)
            {
                return View(education);
            }
            var existingEducation = _context.Educations.Find(education.EducationId);
            if (existingEducation == null)
            {
                return NotFound();
            }
            existingEducation.Degree = education.Degree;
            existingEducation.Department = education.Department;
            existingEducation.SchoolName = education.SchoolName;
            existingEducation.Description = education.Description;
            existingEducation.StartDate = education.StartDate;
            existingEducation.EndDate = education.EndDate;
            existingEducation.IsActive = education.IsActive;
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Eğitim bilgisi başarıyla güncellendi.";
            return RedirectToAction("EducationList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEducation(int id)
        {
            var education = _context.Educations.Find(id);
            if (education == null)
            {
                return NotFound();
            }
            _context.Educations.Remove(education);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Eğitim başarıyla silindi.";
            return RedirectToAction("EducationList");
        }
    }
}
