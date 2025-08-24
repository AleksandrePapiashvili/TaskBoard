namespace TaskBoard.Models
{
    public static class TaskWorkflow
    {
        
        public static bool CanMove(TaskStatus from, TaskStatus to) => from switch
        {
            TaskStatus.Todo when to == TaskStatus.Doing => true,
            TaskStatus.Doing when to is TaskStatus.Todo or TaskStatus.Done => true,
            TaskStatus.Done when to == TaskStatus.Doing => true,
            _ => false
        };
    }
}
