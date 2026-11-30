using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;

namespace MYAcademy_PortfolioProject.NewFolder.ViewComponents.DefaultViewComponents
{
    public class _DefaultSocialMediaComponentPartial : ViewComponent
    {
        private readonly PortfolioContext _context;

        public _DefaultSocialMediaComponentPartial(PortfolioContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(string viewName = "Default")
        {
            var socialMedias = _context.SocialMedias
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToList();
            return View(viewName, socialMedias);
        }
    }
}
