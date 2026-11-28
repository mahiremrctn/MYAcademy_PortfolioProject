using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;
namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SkillController : Controller
    {
        private readonly PortfolioContext _context;

        public SkillController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult SkillList()
        {
            var skills = _context.Skills.OrderByDescending(x => x.Level)
                .ThenBy(x => x.Title)
                .ToList();
            return View(skills);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSkill(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill == null)
            {
                return NotFound();
            }
            _context.Skills.Remove(skill);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Yetenek başarıyla silindi.";
            return RedirectToAction("SkillList");
        }
        [HttpGet]
        public IActionResult CreateSkill()
        {
            return View(new Skill());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSkill(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                return View(skill);
            }
            _context.Skills.Add(skill);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Yetenek başarıyla eklendi.";
            return RedirectToAction("SkillList");
        }
        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill == null)
            {
                return NotFound();
            }
            return View(skill);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSkill(Skill skill)
        {
            if (!ModelState.IsValid)
            {
                return View(skill);
            }
            var existingSkill = _context.Skills.Find(skill.SkillId);
            if (existingSkill == null)
            {
                return NotFound();
            }
            existingSkill.Title = skill.Title;
            existingSkill.Level = skill.Level;
            existingSkill.IconUrl = skill.IconUrl;
            existingSkill.Description = skill.Description;
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Yetenek başarıyla güncellendi.";
            return RedirectToAction("SkillList");
            }
        }
    }
