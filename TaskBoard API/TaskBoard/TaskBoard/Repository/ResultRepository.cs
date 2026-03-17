using TaskBoard.Interface;
using TaskBoard.Models.Schemas;

namespace TaskBoard.Repository
{
    public class ResultRepository : IResultRepository
    {
        public Result<T> Create<T>()
        {
            return new Result<T>
            {
                IsSuccess = false,  
                Data = default,
                ErrorMessage = null
            };
        }
    }
}
