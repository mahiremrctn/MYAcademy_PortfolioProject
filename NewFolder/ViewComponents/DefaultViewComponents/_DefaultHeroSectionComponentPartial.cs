using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;

namespace MYAcademy_PortfolioProject.NewFolder.ViewComponents.DefaultViewComponents
{
    public class _DefaultHeroSectionComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;
        public _DefaultHeroSectionComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value = _context.HeroSections.FirstOrDefault();
            if (value != null)
            {
                ViewBag.greeting = value.Greeting;
                ViewBag.title = value.Title;
                ViewBag.description = value.Description;
                ViewBag.mainImageUrl = value.MainImageUrl;
            }
            ViewBag.experienceYears = _context.Abouts.Select(a => a.ExperienceYears).FirstOrDefault();
            ViewBag.lastExperience = _context.Experiences
                .Where(e => e.IsActive)
                .OrderByDescending(e => e.StartDate)
                .FirstOrDefault();
            ViewBag.skillCount = _context.Skills.Count();
            return View();
        }
    }
}
