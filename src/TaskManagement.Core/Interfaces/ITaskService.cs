using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        Task<TaskItem?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted);
        Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true);
        Task<(TaskItem? Task, string Error)> CreateTaskAsync(TaskItem task);
        Task<(TaskItem? Task, string Error)> UpdateTaskAsync(int id, TaskItem task);
        Task<(bool Success, string Error)> DeleteTaskAsync(int id);
    }
}
