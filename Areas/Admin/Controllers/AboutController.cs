using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutController : Controller
    {
        private readonly PortfolioContext _context;
        private readonly IWebHostEnvironment _env;
        public AboutController(PortfolioContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [HttpGet]
        public IActionResult UpdateAbout()
        {
            var about = _context.Abouts.FirstOrDefault();
            if (about == null)
            {
                about = new About();
            }
            return View(about);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAbout(About about, IFormFile? imageFile)
        {
            ValidateImage(imageFile);
            if (!ModelState.IsValid)
            {
                return View(about);
            }
            var existingAbout = _context.Abouts.FirstOrDefault();
            string? oldImageUrl = null;
            if (existingAbout == null)
            {
                if (imageFile != null)
                {
                    about.ImageUrl = SaveImage(imageFile);
                }
                _context.Abouts.Add(about);
            }
            else
            {
                if (imageFile != null)
                {
                    oldImageUrl = existingAbout.ImageUrl;
                    existingAbout.ImageUrl = SaveImage(imageFile);
                }
                existingAbout.FullName = about.FullName;
                existingAbout.JobTitle = about.JobTitle;
                existingAbout.Title = about.Title;
                existingAbout.Description = about.Description;
                existingAbout.ExperienceYears = about.ExperienceYears;
            }
            _context.SaveChanges();
            DeleteImage(oldImageUrl);
            TempData["SuccessMessage"] = "Hakkımda Bilgileri Güncellendi.";
            return RedirectToAction("UpdateAbout");
        }
        private void ValidateImage(IFormFile? imageFile)
        {
            if (imageFile == null)
            {
                return;
            }
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", "webp" };
            var extension = Path.GetExtension(imageFile.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Sadece .jpg, .jpeg, .png ve .webp uzantılı dosyalar yüklenebilir.");
            }
            if (imageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "Dosya boyutu 2MB'den büyük olamaz.");
            }
        }
        private string SaveImage(IFormFile imageFile)
        {
            var extension = Path.GetExtension(imageFile.FileName).ToLower();
            var fileName = Guid.NewGuid().ToString() + extension;
            var folderPath = Path.Combine(_env.WebRootPath, "images", "about");
            Directory.CreateDirectory(folderPath);
            var filePath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }
            return "/images/about/" + fileName;
        }
        private void DeleteImage(string? imageUrl)
        {
            if (!string.IsNullOrEmpty(imageUrl))
            {
                var filePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }
}
