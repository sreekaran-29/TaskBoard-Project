using TaskBoard.Models.Schemas;

namespace TaskBoard.Interface
{
    public interface IResultRepository
    {
        Result<T> Create<T>();
    }
}
