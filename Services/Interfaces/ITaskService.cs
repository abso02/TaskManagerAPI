using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Services.Interfaces
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetTasksAsync(int userId);
        Task<TaskDto?> GetTaskByIdAsync(int id, int userId);
        Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int userId);
        Task<bool> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId);
        Task<bool> DeleteTaskAsync(int id, int userId);
    }
}
