using TaskBoard.Models;

namespace TaskBoard.Tests
{
    public class TaskItemTests
    {
        [Fact]
        public void NewTask_HasStatusTodo_ByDefault()
        {
            var task = new TaskItem { Title = "Test task" };
            Assert.Equal(TaskBoard.Models.TaskStatus.Todo, task.Status);
        }

        [Fact]
        public void Title_Required_Attribute_ProducesValidationError()
        {
            var t = new TaskItem { Title = "" };
            var results = ValidationHelper.Validate(t);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(TaskItem.Title)));
        }

        [Fact]
        public void Todo_To_Doing_IsAllowed_ByRules()
        {
            var canMove = TaskWorkflow.CanMove(TaskBoard.Models.TaskStatus.Todo, TaskBoard.Models.TaskStatus.Doing);
            Assert.True(canMove);
        }

        [Fact]
        public void Todo_To_Done_IsNotAllowed_ByRules()
        {
            var canMove = TaskWorkflow.CanMove(TaskBoard.Models.TaskStatus.Todo, TaskBoard.Models.TaskStatus.Done);
            Assert.False(canMove);
        }
    }
}
