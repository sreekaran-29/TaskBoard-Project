namespace TaskBoard.Models.Schemas
{
    public class CommonResponseModel<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
    }
}
