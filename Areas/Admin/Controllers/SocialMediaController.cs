using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SocialMediaController : Controller
    {
        private readonly PortfolioContext _context;
        public SocialMediaController(PortfolioContext context)
        {
            _context = context;
        }
        public IActionResult SocialMediaList()
        {
            var values = _context.SocialMedias.OrderBy(x=>x.Name).ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateSocialMedia()
        {
            return View(new SocialMedia());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSocialMedia(SocialMedia socialMedia)
        {
            if (!ModelState.IsValid)
            {
                return View(socialMedia);
            }
            _context.SocialMedias.Add(socialMedia);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Sosyal medya başarıyla eklendi.";
            return RedirectToAction("SocialMediaList");
        }
        [HttpGet]
        public IActionResult UpdateSocialMedia(int id)
        {
            var socialMedia = _context.SocialMedias.Find(id);
            if (socialMedia == null)
            {
                return NotFound();
            }
            return View(socialMedia);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSocialMedia(SocialMedia socialMedia)
        {
            if (!ModelState.IsValid)
            {
                return View(socialMedia);
            }
            var existingSocialMedia = _context.SocialMedias.Find(socialMedia.SocialMediaId);
            if (existingSocialMedia == null)
            {
                return NotFound();
            }
            existingSocialMedia.Name = socialMedia.Name;
            existingSocialMedia.Url = socialMedia.Url;
            existingSocialMedia.IconClass = socialMedia.IconClass;
            existingSocialMedia.IsActive = socialMedia.IsActive;
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Sosyal medya başarıyla güncellendi.";
            return RedirectToAction("SocialMediaList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSocialMedia(int id)
        {
            var socialMedia = _context.SocialMedias.Find(id);
            if (socialMedia == null)
            {
                return NotFound();
            }
            _context.SocialMedias.Remove(socialMedia);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Sosyal medya başarıyla silindi.";
            return RedirectToAction("SocialMediaList");
        }
    }
}
