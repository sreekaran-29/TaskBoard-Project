using Microsoft.EntityFrameworkCore;
using TaskBoard.Helper;
using TaskBoard.Interface;
using TaskBoard.Models;
using TaskBoard.Models.Model;
using TaskBoard.Models.Schemas;

namespace TaskBoard.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly APPDbContext dbcontext;
        private readonly IResultRepository resultRepository;
        private readonly JwtHelper jwtHelper;
        public LoginRepository(APPDbContext _dbcontext, IResultRepository _resultRepository, JwtHelper _jwtHelper)
        {
            dbcontext = _dbcontext;
            resultRepository = _resultRepository;
            jwtHelper = _jwtHelper;
        }

        public async Task<Result<string>> Login(LoginSchema login)
        {
            var res = resultRepository.Create<string>();
            try
            {
                string password = "Test@123";
                string hash = BCrypt.Net.BCrypt.HashPassword(password);
                var chk_usr = await dbcontext.users.Where(c => c.Email == login.Email).FirstOrDefaultAsync();
                if (chk_usr == null)
                {
                    res.IsSuccess = false;
                    res.ErrorMessage = "Invalid email or password.";
                    return res;
                }

                if (!BCrypt.Net.BCrypt.Verify(login.Password, chk_usr.PasswordHash))
                {
                    res.IsSuccess = false;
                    res.ErrorMessage = "Invalid email or password.";
                    return res;
                }

                var token = jwtHelper.GenerateToken(chk_usr);

                res.IsSuccess = true;
                res.Data = token;
            }
            catch(Exception ex)
            {
                res.IsSuccess = false;
                res.ErrorMessage = ex.Message;
                await dbcontext.errorLogs.AddAsync(new ErrorLogs
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace ?? string.Empty,
                    Source = ex.Source ?? string.Empty,
                    UserId = "System",
                    CreatedOn = DateTime.UtcNow
                });
                await dbcontext.SaveChangesAsync();
            }
            return res;
        }

        public async Task<Result<string>> CheckError()
        {
            var result = resultRepository.Create<string>();
            try
            {
                int a = 0;
                int b = 5;
                int c = b / a;

                result.IsSuccess = true;
                result.Data = c.ToString();
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.ToString();
                await dbcontext.errorLogs.AddAsync(new ErrorLogs
                {
                    Message = ex.Message,
                    StackTrace = ex.StackTrace ?? string.Empty,
                    Source = ex.Source ?? string.Empty,
                    UserId = "System",
                    CreatedOn = DateTime.UtcNow
                });
                await dbcontext.SaveChangesAsync();
            }
            return result;
        }
    }
}
