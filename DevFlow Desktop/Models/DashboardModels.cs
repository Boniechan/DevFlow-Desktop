using System.Collections.Generic;
using System.Windows.Media;

namespace DevFlow_Desktop.Models
{
    public class TaskItem
    {
        public string Title { get; set; } = "";
        public string Project { get; set; } = "";
        public string Priority { get; set; } = "Low";      // High | Medium | Low
        public string Status { get; set; } = "To Do";      // To Do | In Progress | Completed
        public string Due { get; set; } = "";
        public bool IsOverdue { get; set; }
    }

    public class DeadlineItem
    {
        public string Day { get; set; } = "";
        public string Month { get; set; } = "";
        public string Priority { get; set; } = "Low";
        public string Title { get; set; } = "";
        public string Project { get; set; } = "";
        public string Remaining { get; set; } = "";
        public Brush Accent { get; set; }
        public Brush RemainingBrush { get; set; }
    }

    public class ProjectItem
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string Health { get; set; } = "On track";   
        public double Progress { get; set; }              
        public Brush Accent { get; set; }
    }

    public class KanbanColumn
    {
        public string Title { get; set; } = "";
        public List<TaskItem> Items { get; set; } = new List<TaskItem>();
    }
    public class ActivityItem
    {
        public string Initials { get; set; } = "";
        public string Actor { get; set; } = "";
        public string Action { get; set; } = "";   
        public string Target { get; set; } = "";
        public string Detail { get; set; } = "";   
        public string Time { get; set; } = "";
        public string Glyph { get; set; } = "\uE72A"; 
    }
}
