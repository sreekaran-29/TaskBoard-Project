using TaskBoard.Models.DTO;
using TaskBoard.Models.Model;
using TaskBoard.Models.Schemas;
using TaskStatus = TaskBoard.Models.Model.TaskStatus;

namespace TaskBoard.Interface
{
    public interface ITaskRepository
    {
        Task<Result<List<TaskStatus>>> GetAllStatus();
        Task<Result<List<TaskDto>>> GetAllTask();
        Task<Result<string>> SaveTask(TaskSchema taskS);
    }
}
