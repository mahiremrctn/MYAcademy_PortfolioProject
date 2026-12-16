using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;

namespace MYAcademy_PortfolioProject.NewFolder.ViewComponents.DefaultViewComponents
{
    public class _DefaultAboutComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;
        public _DefaultAboutComponentPartial(PortfolioContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var about = _context.Abouts.FirstOrDefault();
            ViewBag.ProjectsCount = _context.Projects.Count(p=>p.IsActive);
            ViewBag.CategoriesCount = _context.Categories.Count();
            ViewBag.SkillsCount = _context.Skills.Count();
            return View(about);
        }
    }
}
