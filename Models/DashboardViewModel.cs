using MYAcademy_PortfolioProject.Entities;

namespace MYAcademy_PortfolioProject.Models
{
    public class DashboardViewModel
    {
        public int TotalMessageCount { get; set; }
        public int UnreadMessageCount { get; set; }
        public int ReadMessageCount { get; set; }

        public int ProjectCount { get; set; }
        public int ActiveProjectCount { get; set; }
        public int SkillCount { get; set; }
        public int ExperienceCount { get; set; }
        public int EducationCount { get; set; }

        public List<Message> LastMessages { get; set; } = new();
        public List<string> DayLabels { get; set; } = new();
        public List<int> DayCounts { get; set; } = new();
        public List<CategoryProjectCount> CategorySummaries { get; set; } = new();
        public List<Project> LastProjects { get; set; } = new();
    }
}
