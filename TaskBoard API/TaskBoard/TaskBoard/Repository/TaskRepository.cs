using Microsoft.EntityFrameworkCore;
using System;
using TaskBoard.Interface;
using TaskBoard.Models;
using TaskBoard.Models.DTO;
using TaskBoard.Models.Model;
using TaskBoard.Models.Schemas;
using TaskStatus = TaskBoard.Models.Model.TaskStatus;

namespace TaskBoard.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly APPDbContext dbContext;
        private readonly IResultRepository resultRepository;

        public TaskRepository(APPDbContext _dbContext, IResultRepository _resultRepository)
        {
            dbContext = _dbContext;
            resultRepository = _resultRepository;
        }

        public async Task<Result<List<TaskStatus>>> GetAllStatus()
        {
            var result = resultRepository.Create<List<TaskStatus>>();
            try
            {
                var statusList = await dbContext.taskStatuses.ToListAsync();
                if (statusList.Any())
                {
                    result.IsSuccess = true;
                    result.Data = statusList;
                }
                else
                {
                    result.IsSuccess = false;
                    result.ErrorMessage = "No task statuses found.";
                }
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.ToString();
                await dbContext.errorLogs.AddAsync(new ErrorLogs
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace ?? string.Empty,
                    Source = ex.Source ?? string.Empty,
                    UserId = "System",
                    CreatedOn = DateTime.UtcNow
                });
                await dbContext.SaveChangesAsync();
            }

            return result;
        }

        public async Task<Result<List<TaskDto>>> GetAllTask()
        {
            var res = resultRepository.Create<List<TaskDto>>();
            try
            {
                var tasks = await dbContext.tasks.Include(t => t.TaskStatus).Include(t => t.User).Where(t => t.TaskStatus.Code != "DEL")
                            .Select(t => new TaskDto        
                            {
                                Id = t.Id,
                                Title = t.Title,
                                Description = t.Description,
                                Status = t.TaskStatus.Name,
                                AssignedTo = t.User.Name,
                                OriginalHours = t.OriginalHours,
                                RemainingHours = t.RemainingHours,
                                CompletedHours = t.CompletedHours,
                                Discussion = t.Discussion,
                                CreatedOn = t.CreatedOn
                            })
                            .ToListAsync();

                if (tasks.Any())
                {
                    res.IsSuccess = true;
                    res.Data = tasks;
                }
                else
                {
                    res.IsSuccess = false;
                    res.ErrorMessage = "No tasks found.";
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.ErrorMessage = ex.ToString();
                await dbContext.errorLogs.AddAsync(new ErrorLogs
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace ?? string.Empty,
                    Source = ex.Source ?? string.Empty,
                    UserId = "System",
                    CreatedOn = DateTime.UtcNow
                });
                await dbContext.SaveChangesAsync();
            }
            return res;
        }

        public async Task<Result<string>> SaveTask(TaskSchema task)
        {
            var res = resultRepository.Create<string>();
            try
            {
                if (task.Id != null)
                {
                    var existing = await dbContext.tasks.FindAsync(task.Id);
                    if (existing == null)
                    {
                        res.IsSuccess = false;
                        res.ErrorMessage = "Task not found.";
                        return res;
                    }
                    existing.Title = task.Title;
                    existing.Description = task.Description;
                    existing.StatusId = task.StatusId;
                    existing.UserId = task.UserId;
                    existing.OriginalHours = task.OriginalHours;
                    existing.RemainingHours = task.RemainingHours;
                    existing.CompletedHours = task.CompletedHours;
                }
                else
                {
                    var newTask = new Tasks
                    {
                        Title = task.Title,
                        Description = task.Description,
                        StatusId = task.StatusId,
                        UserId = task.UserId,
                        OriginalHours = task.OriginalHours,
                        RemainingHours = task.RemainingHours,
                        CompletedHours = task.CompletedHours,
                        CreatedOn = DateTime.UtcNow
                    };
                    await dbContext.tasks.AddAsync(newTask);
                }

                await dbContext.SaveChangesAsync();
                res.IsSuccess = true;
                res.Data = task.Id != null ? "Task updated successfully." : "Task created successfully.";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.ErrorMessage = ex.Message;
                await dbContext.errorLogs.AddAsync(new ErrorLogs
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace ?? string.Empty,
                    Source = ex.Source ?? string.Empty,
                    UserId = "System",
                    CreatedOn = DateTime.UtcNow
                });
                await dbContext.SaveChangesAsync();
            }
            return res;
        }

    }
}