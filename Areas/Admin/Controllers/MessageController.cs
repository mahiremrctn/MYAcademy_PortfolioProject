using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MessageController : Controller
    {
        private readonly PortfolioContext _context;

        public MessageController(PortfolioContext context)
        {
            _context = context;
        }

        public IActionResult MessageList()
        {
            var messages = _context.Messages
                .OrderByDescending(m => m.SendDate)
                .ToList();
            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleReadStatus(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
            {
                return NotFound();
            }
            message.IsRead = !message.IsRead;
            _context.SaveChanges();
            if (message.IsRead)
            {
                TempData["SuccessMessage"] = "Mesaj okundu olarak işaretlendi.";
            }
            else
            {
                TempData["SuccessMessage"] = "Mesaj okunmadı olarak işaretlendi.";
            }
            return RedirectToAction("MessageList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMessage(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
            {
                return NotFound();
            }
            _context.Messages.Remove(message);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Mesaj başarıyla silindi.";
            return RedirectToAction("MessageList");
        }
    }
}
