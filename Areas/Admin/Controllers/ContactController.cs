using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactController : Controller
    {
        private readonly PortfolioContext _context;

        public ContactController(PortfolioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult UpdateContact()
        {
            var contact = _context.Contacts.FirstOrDefault();
            if (contact == null)
            {
                contact = new Contact();
            }
            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateContact(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View(contact);
            }
            var existingContact = _context.Contacts.FirstOrDefault();
            if (existingContact == null)
            {
                _context.Contacts.Add(contact);
            }
            else
            {
                existingContact.Title = contact.Title;
                existingContact.Description = contact.Description;
                existingContact.Email = contact.Email;
                existingContact.Location = contact.Location;
                existingContact.PhoneNumber = contact.PhoneNumber;
            }
            _context.SaveChanges();
            TempData["SuccessMessage"] = "İletişim bilgileri güncellendi.";
            return RedirectToAction("UpdateContact");
        }
    }
}
