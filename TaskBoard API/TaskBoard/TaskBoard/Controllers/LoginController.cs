using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Interface;
using TaskBoard.Models;
using TaskBoard.Models.Schemas;

namespace TaskBoard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly APPDbContext dbContext;
        private readonly ILoginRepository loginRepository;
        public LoginController(APPDbContext _dbcontext, ILoginRepository _loginrepo)
        {
            dbContext = _dbcontext;
            loginRepository = _loginrepo;
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginSchema login)
        {
            try
            {
                var result = await  loginRepository.Login(login);
                if (result.IsSuccess)
                {
                    return Ok(new CommonResponseModel<Object>
                    {
                        Data = result.Data,
                        IsSuccess = true,
                        Message = "Logged In Successfully",
                        StatusCode = StatusCodes.Status200OK
                    });
                }
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message = result.ErrorMessage,
                    StatusCode = StatusCodes.Status400BadRequest
                });
            }
            catch(Exception ex)
            {
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message = ex.Message,
                    StatusCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        [HttpGet]
        [Route("CheckError")]
        public async Task<IActionResult> CheckError()
        {
            try
            {
                var result = await loginRepository.CheckError();
                if (result.IsSuccess)
                {
                    return Ok(new CommonResponseModel<Object>
                    {
                        Data = result.Data,
                        IsSuccess = true,
                        Message = "Checked Successfully",
                        StatusCode = StatusCodes.Status200OK
                    });
                }
                return Ok(new CommonResponseModel<Object>
                {
                    Data = null,
                    IsSuccess = false,
                    Message= result.ErrorMessage,
                    StatusCode = StatusCodes.Status400BadRequest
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
