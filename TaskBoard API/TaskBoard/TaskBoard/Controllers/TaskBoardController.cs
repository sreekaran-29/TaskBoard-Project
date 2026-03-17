using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Interface;
using TaskBoard.Models.Schemas;
using TaskStatus = TaskBoard.Models.Model.TaskStatus;

namespace TaskBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class TaskBoardController : ControllerBase
    {
        private readonly ITaskRepository taskRepository;
        public TaskBoardController(ITaskRepository _taskRepository)
        {
            taskRepository = _taskRepository;
        }

        [HttpGet]
        [Route("GetAllTaskStatus")]
        public async Task<IActionResult> GetAllTaskStatus()
        {
            try
            {
                var result = await taskRepository.GetAllStatus();
                if (result.IsSuccess)
                {
                    return Ok(new CommonResponseModel<List<TaskStatus>>
                    {
                        Data = result.Data,
                        IsSuccess = true,
                        Message = "Task statuses retrieved successfully.",
                        StatusCode = StatusCodes.Status200OK,
                    });
                }
                else
                {
                    return Ok(new CommonResponseModel<Object>
                    {
                        Data = null,
                        IsSuccess = false,
                        Message = result.ErrorMessage,
                        StatusCode = StatusCodes.Status404NotFound,
                    });
                }
            }
            catch (Exception ex)
            {
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message = ex.Message,
                    StatusCode = StatusCodes.Status500InternalServerError,
                });
            }
        }

        [HttpGet]
        [Route("GetAllTask")]
        public async Task<IActionResult> GetAllTask()
        {
            try
            {
                var result = await taskRepository.GetAllTask();
                if (result.IsSuccess)
                {
                    return Ok(new CommonResponseModel<Object>
                    {
                        Data = result.Data,
                        IsSuccess = result.IsSuccess,
                        Message = "Tasks Retrieved Successfully",
                        StatusCode = StatusCodes.Status200OK,
                    });
                }
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message= result.ErrorMessage,
                    StatusCode = StatusCodes.Status404NotFound
                });
            }
            catch (Exception ex)
            {
                return Ok(new CommonResponseModel<object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message = ex.Message,
                    StatusCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        [HttpPost]
        [Route("SaveTask")]
        public async Task<IActionResult> SaveTask(TaskSchema task)
        {
            try
            {
                var result = await taskRepository.SaveTask(task);
                if (result.IsSuccess)
                {
                    return Ok(new CommonResponseModel<Object>
                    {
                        Data = result.Data,
                        IsSuccess = true,
                        Message = "Task Saved Successfully",
                        StatusCode = StatusCodes.Status200OK,
                    });
                }
                return Ok(new CommonResponseModel<Object>
                {
                    Data= null,
                    IsSuccess = false,
                    Message= result.ErrorMessage,
                    StatusCode= StatusCodes.Status400BadRequest
                });
            }
            catch(Exception ex)
            {
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message = ex.Message,
                    StatusCode= StatusCodes.Status500InternalServerError
                });
            }
        }
    }
}
