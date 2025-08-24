using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty; 

        public string? Description { get; set; } 

        public TaskStatus Status { get; set; } = TaskStatus.Todo; 

        public TaskPriority Priority { get; set; } = TaskPriority.Medium; 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
    }
}
