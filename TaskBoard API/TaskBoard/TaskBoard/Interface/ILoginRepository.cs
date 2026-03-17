using TaskBoard.Models.Schemas;

namespace TaskBoard.Interface
{
    public interface ILoginRepository
    {
        Task<Result<string>> Login(LoginSchema login);
        Task<Result<string>> CheckError();
    }
}
