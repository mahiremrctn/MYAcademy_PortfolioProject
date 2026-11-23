using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HeroSectionController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _env;
        public HeroSectionController(PortfolioContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [HttpGet]
        public IActionResult UpdateHeroSection()
        {
            var heroSection = _context.HeroSections.FirstOrDefault();
            if (heroSection == null)
            {
                heroSection = new HeroSection();
            }
            return View(heroSection);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateHeroSection(HeroSection heroSection, IFormFile? imageFile)
        {
            ValidateImage(imageFile);
            if (!ModelState.IsValid)
            {
                return View(heroSection);
            }
            var existingHeroSection = _context.HeroSections.FirstOrDefault();
            string? oldImageUrl = null;
            if (existingHeroSection == null)
            {
                if (imageFile != null)
                {
                    heroSection.MainImageUrl = SaveImage(imageFile);
                }
                _context.HeroSections.Add(heroSection);
            }
            else
            {
                if (imageFile != null)
                {
                    oldImageUrl = existingHeroSection.MainImageUrl;
                    existingHeroSection.MainImageUrl = SaveImage(imageFile);
                }
                existingHeroSection.Greeting = heroSection.Greeting;
                existingHeroSection.Title = heroSection.Title;
                existingHeroSection.Description = heroSection.Description;
            }
            _context.SaveChanges();
            DeleteImage(oldImageUrl);
            TempData["SuccessMessage"] = "Ana Sayfa Bilgileri Güncellendi.";
            return RedirectToAction("UpdateHeroSection");

        }
        private void ValidateImage(IFormFile? imageFile)
        {
                if (imageFile ==  null)
                {
                    return;
                }
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("imageFile", "Sadece .jpg, .jpeg, .png ve .webp uzantılı dosyalar yüklenebilir.");
                }
                if (imageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("imageFile", "Dosya boyutu 2MB'den büyük olamaz.");
                }
            }
        private string SaveImage(IFormFile imageFile)
        {
            var extension = Path.GetExtension(imageFile.FileName).ToLower();
            var fileName = Guid.NewGuid().ToString() + extension;
            var folderPath = Path.Combine(_env.WebRootPath, "images", "hero");
            Directory.CreateDirectory(folderPath);
            var filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }
            return "/images/hero/" + fileName;
        }
        
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                {
                return;
            }
            var filePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}