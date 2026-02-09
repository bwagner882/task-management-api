using Todo.Models;

namespace Todo.Repositories
{
    public interface ITaskRepository
    {

        Task<IEnumerable<TaskItem>> GetAllTasksAsync();

        Task<TaskItem?> GetTaskByIdAsync(int id);

        Task<TaskItem> CreateTaskAsync(TaskItem task);

        Task<TaskItem?> UpdateTaskAsync(TaskItem task);

        Task<bool> DeleteTaskAsync(int id);
    }
}