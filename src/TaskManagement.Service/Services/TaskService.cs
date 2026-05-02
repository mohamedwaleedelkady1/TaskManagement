using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Service.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted)
        {
            return await _taskRepository.GetByCompletionStatusAsync(isCompleted);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true)
        {
            return await _taskRepository.GetSortedByDueDateAsync(ascending);
        }

        public async Task<(TaskItem? Task, string Error)> CreateTaskAsync(TaskItem task)
        {
            var validationError = ValidateTask(task);
            if (!string.IsNullOrEmpty(validationError))
            {
                return (null, validationError);
            }

            var createdTask = await _taskRepository.CreateAsync(task);
            return (createdTask, string.Empty);
        }

        public async Task<(TaskItem? Task, string Error)> UpdateTaskAsync(int id, TaskItem task)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
            {
                return (null, "Task not found.");
            }

            var validationError = ValidateTask(task);
            if (!string.IsNullOrEmpty(validationError))
            {
                return (null, validationError);
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.IsCompleted = task.IsCompleted;
            existingTask.DueDate = task.DueDate;

            var updatedTask = await _taskRepository.UpdateAsync(existingTask);
            return (updatedTask, string.Empty);
        }

        public async Task<(bool Success, string Error)> DeleteTaskAsync(int id)
        {
            var exists = await _taskRepository.ExistsAsync(id);
            if (!exists)
            {
                return (false, "Task not found.");
            }

            var success = await _taskRepository.DeleteAsync(id);
            return (success, success ? string.Empty : "Failed to delete task.");
        }

        private string ValidateTask(TaskItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                return "Title is required.";
            }

            if (task.Title.Length > 100)
            {
                return "Title cannot exceed 100 characters.";
            }

            if (!string.IsNullOrEmpty(task.Description) && task.Description.Length > 500)
            {
                return "Description cannot exceed 500 characters.";
            }

            if (task.DueDate.HasValue && task.DueDate.Value < DateTime.UtcNow.Date)
            {
                return "Due date must be in the future.";
            }

            return string.Empty;
        }
    }
}
