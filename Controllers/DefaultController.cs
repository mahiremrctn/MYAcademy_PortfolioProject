using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;
namespace MYAcademy_PortfolioProject.Controllers
{
    public class DefaultController : Controller
    {
        private readonly PortfolioContext _context;
        public DefaultController(PortfolioContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendMessage(Message message)
        {
            if (!ModelState.IsValid)
            {
                TempData["ContactError"] = "Mesaj gönderilemedi. Lütfen zorunlu alanları doğru doldurun.";
                return RedirectToAction("Index", "Default", null, "contact");
            }
            message.SendDate = DateTime.Now;
            message.IsRead = false;

            _context.Messages.Add(message);
            _context.SaveChanges();

            TempData["ContactSuccess"] = "Mesajın başarıyla gönderildi. En kısa sürede dönüş yapacağım.";
            return RedirectToAction("Index", "Default", null, "contact");
        }
    }
}
