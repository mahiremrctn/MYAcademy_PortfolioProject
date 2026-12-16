using MYAcademy_PortfolioProject.Models;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_PortfolioProject.Context;
using Microsoft.EntityFrameworkCore;

namespace MYAcademy_PortfolioProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly PortfolioContext _context;
        public DashboardController(PortfolioContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalMessageCount = _context.Messages.Count(),
                UnreadMessageCount = _context.Messages.Count(m => !m.IsRead),
                ReadMessageCount = _context.Messages.Count(m => m.IsRead),

                ProjectCount = _context.Projects.Count(),
                ActiveProjectCount = _context.Projects.Count(p => p.IsActive),
                SkillCount = _context.Skills.Count(),
                ExperienceCount = _context.Experiences.Count(),
                EducationCount = _context.Educations.Count(),

                LastMessages = _context.Messages
                    .OrderByDescending(m => m.SendDate)
                    .Take(5)
                    .ToList(),
                CategorySummaries = _context.Projects
                    .GroupBy(p => p.Category!.CategoryName)
                    .Select(g => new CategoryProjectCount
                    {
                        CategoryName = g.Key,
                        ProjectCount = g.Count()
                    })
                    .OrderByDescending(c => c.ProjectCount)
                    .ToList(),

                                LastProjects = _context.Projects
                    .Include(p => p.Category)
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(3)
                    .ToList()
            };
            var startDate = DateTime.Today.AddDays(-6);

            var dailyCounts = _context.Messages
                .Where(m => m.SendDate >= startDate)
                .GroupBy(m => m.SendDate.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToList();

            for (int i = 0; i < 7; i++)
            {
                var day = startDate.AddDays(i);
                var found = dailyCounts.FirstOrDefault(d => d.Day == day);

                model.DayLabels.Add(day.ToString("dd.MM"));
                model.DayCounts.Add(found == null ? 0 : found.Count);
            }

            return View(model);
        }
    }
}
